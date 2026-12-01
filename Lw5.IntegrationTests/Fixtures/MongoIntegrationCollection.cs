using Xunit;

namespace Lw5.IntegrationTests.Fixtures;

// One database fixture serializes the API tests and avoids racing embedded mongod processes.
[CollectionDefinition("MongoDB integration")]
public sealed class MongoIntegrationCollection : ICollectionFixture<CustomMongoWebApplicationFactory> { }
