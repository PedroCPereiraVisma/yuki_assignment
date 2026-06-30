namespace YukiAssignmentBlog.Application.DTOs
{
    public record CreatePostRequest(int AuthorId, string Title, string Description, string Content);
}
