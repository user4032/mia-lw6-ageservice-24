using Xunit;

namespace Lw6.IntegrationTests.Fixtures;

// One database fixture serializes the API tests and avoids racing embedded mongod processes.
[CollectionDefinition("MongoDB integration")]
public sealed class MongoIntegrationCollection : ICollectionFixture<CustomMongoWebApplicationFactory> { }
