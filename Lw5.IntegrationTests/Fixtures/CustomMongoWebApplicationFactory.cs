using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Mongo2Go;
using MongoDB.Driver;
using Xunit;

namespace Lw5.IntegrationTests.Fixtures;

public class CustomMongoWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private MongoDbRunner? _runner;
    private MongoClient? _client;
    private string _connectionString = "";
    private readonly string _databaseName = "smart_parking_test_" + Guid.NewGuid().ToString("N");
    public IMongoDatabase TestDatabase { get; private set; } = null!;

    public Task InitializeAsync()
    {
        _connectionString = Environment.GetEnvironmentVariable("MONGODB_TEST_CONNECTION_STRING") ?? "";
        if (string.IsNullOrWhiteSpace(_connectionString))
        {
            _runner = MongoDbRunner.Start();
            _connectionString = _runner.ConnectionString;
        }
        _client = new MongoClient(_connectionString);
        TestDatabase = _client.GetDatabase(_databaseName);
        return Task.CompletedTask;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["MongoDb:ConnectionString"] = _connectionString,
                ["MongoDb:DatabaseName"] = _databaseName
            }));
    }

    public new async Task DisposeAsync()
    {
        await base.DisposeAsync();
        if (_client is not null) await _client.DropDatabaseAsync(_databaseName);
        _runner?.Dispose();
    }
}
