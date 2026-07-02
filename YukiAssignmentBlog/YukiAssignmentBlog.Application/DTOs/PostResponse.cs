namespace YukiAssignmentBlog.Application.DTOs
{
    public class PostResponse
    {
        public int Id { get; init; }
        public int AuthorId { get; init; }
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string Content { get; init; } = string.Empty;
        public AuthorResponse? Author { get; init; }

        public PostResponse(int id, int authorId, string title, string description, string content, AuthorResponse? author = null)
        {
            Id = id;
            AuthorId = authorId;
            Title = title;
            Description = description;
            Content = content;
            Author = author;
        }

        public PostResponse() { }
    }
}
