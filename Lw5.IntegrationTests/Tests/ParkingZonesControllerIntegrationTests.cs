using System.Net;
using System.Net.Http.Json;
using Lw5.IntegrationTests.Fixtures;
using MongoDB.Bson;
using MongoDB.Driver;
using SmartParkingApi.Models;
using Xunit;

namespace Lw5.IntegrationTests.Tests;

[Collection("MongoDB integration")]
public class ParkingZonesControllerIntegrationTests : IAsyncLifetime
{
    private readonly CustomMongoWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public ParkingZonesControllerIntegrationTests(CustomMongoWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    public async Task InitializeAsync()
    {
        await _factory.TestDatabase.GetCollection<BsonDocument>("parking_zones")
            .DeleteManyAsync(FilterDefinition<BsonDocument>.Empty);
    }

    public Task DisposeAsync() { _client.Dispose(); return Task.CompletedTask; }

    [Fact]
    public async Task CreateAndGetZone_ValidPayload_PersistsInMongoAndReturnsCreated()
    {
        var request = new { Name = "Center Zone A", Capacity = 25, HourlyRate = 40m, DailyRate = 300m, IsGreenZone = true };

        var postResponse = await _client.PostAsJsonAsync("/api/parking-zones", request);

        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);
        var getResponse = await _client.GetAsync(postResponse.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var fetched = await getResponse.Content.ReadFromJsonAsync<ParkingZone>();
        Assert.NotNull(fetched);
        Assert.Equal(request.Name, fetched.Name);
        Assert.Equal(request.Capacity, fetched.Capacity);

        var countInDb = await _factory.TestDatabase.GetCollection<BsonDocument>("parking_zones")
            .CountDocumentsAsync(FilterDefinition<BsonDocument>.Empty);
        Assert.Equal(1, countInDb);
    }

    [Fact]
    public async Task Create_BehindHttpsProxy_LocationDoesNotDowngradeToHttp()
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/parking-zones");
        request.Headers.Add("X-Forwarded-Proto", "https");
        request.Content = JsonContent.Create(new { Name = "HTTPS proxy", Capacity = 24,
            HourlyRate = 30m, DailyRate = 200m, IsGreenZone = false });
        var response = await _client.SendAsync(request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var location = response.Headers.Location;
        Assert.NotNull(location);
        Assert.True(!location.IsAbsoluteUri || location.Scheme == Uri.UriSchemeHttps);
        Assert.Equal(HttpStatusCode.OK, (await _client.GetAsync(location)).StatusCode);
    }

    [Fact]
    public async Task GetZoneById_NonExistentId_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/parking-zones/674500000000000000000001");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateZone_InvalidPayload_ReturnsBadRequest()
    {
        var invalidRequest = new { Name = "", Capacity = -5, HourlyRate = 40m, DailyRate = 300m, IsGreenZone = false };
        var response = await _client.PostAsJsonAsync("/api/parking-zones", invalidRequest);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateAndDeleteZone_ExistingZone_ReturnsNoContent()
    {
        var createRequest = new { Name = "North Zone", Capacity = 15, HourlyRate = 30m, DailyRate = 200m, IsGreenZone = false };
        var postResponse = await _client.PostAsJsonAsync("/api/parking-zones", createRequest);
        var created = await postResponse.Content.ReadFromJsonAsync<ParkingZone>();
        Assert.NotNull(created);

        var updateRequest = new { Name = "North Zone Updated", Capacity = 20, HourlyRate = 35m, DailyRate = 220m, IsGreenZone = true };
        var putResponse = await _client.PutAsJsonAsync($"/api/parking-zones/{created.Id}", updateRequest);
        Assert.Equal(HttpStatusCode.NoContent, putResponse.StatusCode);
        var updated = await _factory.TestDatabase.GetCollection<ParkingZone>("parking_zones")
            .Find(z => z.Id == created.Id).SingleAsync();
        Assert.Equal("North Zone Updated", updated.Name);
        Assert.Equal(20, updated.Capacity);
        Assert.Equal(35m, updated.HourlyRate);

        var deleteResponse = await _client.DeleteAsync($"/api/parking-zones/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var countInDb = await _factory.TestDatabase.GetCollection<BsonDocument>("parking_zones")
            .CountDocumentsAsync(FilterDefinition<BsonDocument>.Empty);
        Assert.Equal(0, countInDb);
    }

    [Fact]
    public async Task GetAll_EmptyDatabase_ReturnsEmptyArray()
    {
        var response = await _client.GetAsync("/api/parking-zones");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty((await response.Content.ReadFromJsonAsync<List<ParkingZone>>())!);
    }
    [Theory]
    [InlineData("missing")]
    [InlineData("674500000000000000000001")]
    public async Task UpdateAndDelete_MissingResource_ReturnNotFound(string id)
    {
        var request = new {Name="Zone",Capacity=10,HourlyRate=20m,DailyRate=100m,IsGreenZone=false};
        var put = await _client.PutAsJsonAsync($"/api/parking-zones/{id}",request);
        var delete = await _client.DeleteAsync($"/api/parking-zones/{id}");
        Assert.Equal(HttpStatusCode.NotFound,put.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,delete.StatusCode);
    }
    [Theory]
    [InlineData(" ",10,20,100)]
    [InlineData("Zone",0,20,100)]
    [InlineData("Zone",10,-1,100)]
    [InlineData("Zone",10,20,-1)]
    public async Task CreateAndUpdate_InvalidFields_ReturnBadRequestWithoutPersistence(string name,int capacity,int hourly,int daily)
    {
        var request = new {Name=name,Capacity=capacity,HourlyRate=hourly,DailyRate=daily,IsGreenZone=false};
        var post = await _client.PostAsJsonAsync("/api/parking-zones",request);
        var put = await _client.PutAsJsonAsync("/api/parking-zones/674500000000000000000001",request);
        Assert.Equal(HttpStatusCode.BadRequest,post.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,put.StatusCode);
        Assert.Equal(0,await _factory.TestDatabase.GetCollection<BsonDocument>("parking_zones").CountDocumentsAsync(FilterDefinition<BsonDocument>.Empty));
    }
    [Fact]
    public async Task GetAll_CreatedZone_ReturnsPersistedBodyAndTrimmedName()
    {
        var request = new {Name="  South  ",Capacity=10,HourlyRate=0m,DailyRate=0m,IsGreenZone=false};
        var created = await _client.PostAsJsonAsync("/api/parking-zones",request);
        Assert.Equal(HttpStatusCode.Created,created.StatusCode);
        var all = await _client.GetFromJsonAsync<List<ParkingZone>>("/api/parking-zones");
        var zone = Assert.Single(all!);
        Assert.Equal("South",zone.Name);
        Assert.True(ObjectId.TryParse(zone.Id,out _));
    }
}
