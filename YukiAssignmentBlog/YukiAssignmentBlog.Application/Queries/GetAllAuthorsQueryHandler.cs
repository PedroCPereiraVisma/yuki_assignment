using YukiAssignmentBlog.Application.DTOs;
using YukiAssignmentBlog.Application.Interfaces;
using YukiAssignmentBlog.Domain.Ports;

namespace YukiAssignmentBlog.Application.Queries
{
    public class GetAllAuthorsQueryHandler : IQueryHandler<GetAllAuthorsQuery, IReadOnlyList<AuthorResponse>>
    {
        private readonly IAuthorRepository _authorRepository;

        public GetAllAuthorsQueryHandler(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        public async Task<IReadOnlyList<AuthorResponse>> HandleAsync(GetAllAuthorsQuery query)
        {
            var authors = await _authorRepository.GetAllAsync();

            return authors
                .Select(a => new AuthorResponse(a.Id, a.Name, a.Surname))
                .ToList();
        }
    }
}
