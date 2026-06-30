using Microsoft.EntityFrameworkCore;
using YukiAssignmentBlog.Domain.Entities;
using YukiAssignmentBlog.Domain.Ports;
using YukiAssignmentBlog.Infrastructure.Persistence;

namespace YukiAssignmentBlog.Infrastructure.Repositories
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly BlogDbContext _context;

        public AuthorRepository(BlogDbContext context)
        {
            _context = context;
        }

        public async Task<Author?> GetByIdAsync(int id)
        {
            return await _context.Authors.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Authors.AnyAsync(a => a.Id == id);
        }

        public async Task<IReadOnlyList<Author>> GetAllAsync()
        {
            return await _context.Authors.ToListAsync();
        }
    }
}
