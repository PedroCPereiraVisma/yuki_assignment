namespace YukiAssignmentBlog.Application.DTOs
{
    public class AuthorResponse
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Surname { get; init; } = string.Empty;

        public AuthorResponse(int id, string name, string surname)
        {
            Id = id;
            Name = name;
            Surname = surname;
        }

        public AuthorResponse() { }
    }
}
