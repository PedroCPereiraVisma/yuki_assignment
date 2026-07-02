namespace YukiAssignmentBlog.Application.Commands
{
    public record CreatePostCommand(int AuthorId, string Title, string Description, string Content);
}
