using YukiAssignmentBlog.Domain.Entities;

namespace YukiAssignmentBlog.Infrastructure.Persistence.Seeding
{
    public static class DatabaseSeeder
    {
        public static void Seed(BlogDbContext context)
        {
            if (context.Authors.Any())
                return;

            var authors = new List<Author>
            {
                new() { Name = "Samuel", Surname = "Colt" },
                new() { Name = "Annie", Surname = "Oakley" },
                new() { Name = "Eugene", Surname = "Stoner" }
            };

            context.Authors.AddRange(authors);
            context.SaveChanges();

            var posts = new List<Post>
            {
                new()
                {
                    AuthorId = authors[0].Id,
                    Title = "Getting Started with C#",
                    Description = "A beginner's guide to C# programming",
                    Content = "C# is a modern, object-oriented programming language developed by Microsoft..."
                },
                new()
                {
                    AuthorId = authors[1].Id,
                    Title = "Docker for .NET Developers",
                    Description = "How to containerize your .NET applications",
                    Content = "Docker allows you to package your application and its dependencies into a container..."
                }
            };

            context.Posts.AddRange(posts);
            context.SaveChanges();
        }
    }
}
