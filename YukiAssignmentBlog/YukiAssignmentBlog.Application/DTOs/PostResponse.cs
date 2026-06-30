namespace YukiAssignmentBlog.Application.DTOs
{
    public record PostResponse(int Id, int AuthorId, string Title, string Description, string Content, AuthorResponse? Author = null);
}
