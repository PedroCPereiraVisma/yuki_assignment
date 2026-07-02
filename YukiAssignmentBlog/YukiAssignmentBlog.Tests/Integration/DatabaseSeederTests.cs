using Microsoft.Extensions.DependencyInjection;
using YukiAssignmentBlog.Infrastructure.Persistence;
using YukiAssignmentBlog.Infrastructure.Persistence.Seeding;

namespace YukiAssignmentBlog.Tests.Integration
{
    [Collection("Integration")]
    public class DatabaseSeederTests(BlogApiFactory factory) : IntegrationTestBase(factory)
    {
        [Fact]
        public void Seed_WhenAuthorsAlreadyExist_DoesNothing()
        {
            // Arrange - the app is already seeded on startup, so authors exist
            using var scope = Factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<BlogDbContext>();
            var countBefore = db.Authors.Count();

            // Act - running the seeder again should hit the guard and return early
            DatabaseSeeder.Seed(db);

            // Assert - nothing was duplicated
            Assert.Equal(countBefore, db.Authors.Count());
        }
    }
}
