using Microsoft.Extensions.DependencyInjection;
using YukiAssignmentBlog.Domain.Entities;
using YukiAssignmentBlog.Infrastructure.Persistence;

namespace YukiAssignmentBlog.Tests.Integration
{
    public abstract class IntegrationTestBase
    {
        protected readonly HttpClient Client;
        private readonly BlogApiFactory _factory;

        protected IntegrationTestBase(BlogApiFactory factory)
        {
            _factory = factory;
            Client = factory.CreateClient();
        }

        // Inserts an author directly into the DB and returns it, so each test owns the data it depends on.
        protected async Task<Author> SeedAuthorAsync(string name = "Buffalo", string surname = "Bill")
        {
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<BlogDbContext>();

            var author = new Author { Name = name, Surname = surname };

            db.Authors.Add(author);

            await db.SaveChangesAsync();
            return author;
        }
    }
}
