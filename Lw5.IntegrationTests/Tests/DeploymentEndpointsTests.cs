using System.Net;
using Lw5.IntegrationTests.Fixtures;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MongoDB.Driver;
using Xunit;

namespace Lw5.IntegrationTests.Tests;

public class DeploymentEndpointsTests(CustomMongoWebApplicationFactory factory)
    : IClassFixture<CustomMongoWebApplicationFactory>
{
    [Fact]
    public async Task Root_RedirectsToSwagger()
    {
        using var client = factory.CreateClient(new() { AllowAutoRedirect = false });
        var response = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/swagger", response.Headers.Location?.ToString());
    }

    [Fact]
    public async Task Swagger_ListsParkingApi()
    {
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/swagger/v1/swagger.json");
        response.EnsureSuccessStatusCode();
        Assert.Contains("/api/parking-zones", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Liveness_ReturnsOk()
    {
        using var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/live")).StatusCode);
    }

    [Fact]
    public async Task Readiness_WithWorkingMongo_ReturnsOk()
    {
        using var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/ready")).StatusCode);
    }

    [Fact]
    public async Task UnavailableMongo_ReadinessFailsButLivenessStaysOk()
    {
        using var unavailable = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IMongoClient>();
            services.AddSingleton<IMongoClient>(new MongoClient(new MongoClientSettings
            {
                Server = new MongoServerAddress("127.0.0.1", 1),
                ServerSelectionTimeout = TimeSpan.FromMilliseconds(200),
                ConnectTimeout = TimeSpan.FromMilliseconds(200)
            }));
        }));
        using var client = unavailable.CreateClient();
        var response = await client.GetAsync("/health/ready");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("Unhealthy", await response.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/live")).StatusCode);
    }
}
