using Microsoft.EntityFrameworkCore;
using YukiAssignmentBlog.Domain.Entities;
using YukiAssignmentBlog.Domain.Ports;
using YukiAssignmentBlog.Infrastructure.Persistence;

namespace YukiAssignmentBlog.Infrastructure.Repositories
{
    public class PostRepository : IPostRepository
    {
        private readonly BlogDbContext _context;

        public PostRepository(BlogDbContext context)
        {
            _context = context;
        }

        public async Task<Post?> GetByIdAsync(int id, bool includeAuthor = false)
        {
            var query = _context.Posts.AsQueryable();

            if (includeAuthor)
                query = query.Include(p => p.Author);

            return await query.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Post> CreateAsync(Post post)
        {
            _context.Posts.Add(post);
            await _context.SaveChangesAsync();
            return post;
        }
    }
}
