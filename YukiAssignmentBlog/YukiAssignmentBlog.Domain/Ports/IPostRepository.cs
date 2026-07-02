using YukiAssignmentBlog.Domain.Entities;

namespace YukiAssignmentBlog.Domain.Ports
{
    public interface IPostRepository
    {
        Task<Post?> GetByIdAsync(int id, bool includeAuthor = false);
        Task<Post> CreateAsync(Post post);
    }
}
