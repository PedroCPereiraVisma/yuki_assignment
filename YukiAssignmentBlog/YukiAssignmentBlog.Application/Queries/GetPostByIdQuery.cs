namespace YukiAssignmentBlog.Application.Queries
{
    public record GetPostByIdQuery(int Id, bool IncludeAuthor = false);
}
