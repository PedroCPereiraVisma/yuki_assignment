namespace YukiAssignmentBlog.Tests.Integration
{
    // All integration test classes marked [Collection("Integration")] share one BlogApiFactory
    // (and therefore one SQL Server container), and run sequentially rather than in parallel.
    [CollectionDefinition("Integration")]
    public class IntegrationCollection : ICollectionFixture<BlogApiFactory>;
}
