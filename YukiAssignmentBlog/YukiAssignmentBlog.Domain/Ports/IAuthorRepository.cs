using YukiAssignmentBlog.Domain.Entities;

namespace YukiAssignmentBlog.Domain.Ports
{
    public interface IAuthorRepository
    {
        Task<Author?> GetByIdAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IReadOnlyList<Author>> GetAllAsync();
    }
}
