using YukiAssignmentBlog.Application.DTOs;
using YukiAssignmentBlog.Application.Interfaces;
using YukiAssignmentBlog.Domain.Ports;

namespace YukiAssignmentBlog.Application.Queries
{
    public class GetPostByIdQueryHandler : IQueryHandler<GetPostByIdQuery, PostResponse?>
    {
        private readonly IPostRepository _postRepository;

        public GetPostByIdQueryHandler(IPostRepository postRepository)
        {
            _postRepository = postRepository;
        }

        public async Task<PostResponse?> HandleAsync(GetPostByIdQuery query)
        {
            var post = await _postRepository.GetByIdAsync(query.Id, query.IncludeAuthor);

            if (post is null)
                return null;

            AuthorResponse? authorResponse = null;
            if (query.IncludeAuthor && post.Author is not null)
            {
                authorResponse = new AuthorResponse(post.Author.Id, post.Author.Name, post.Author.Surname);
            }

            return new PostResponse(post.Id, post.AuthorId, post.Title, post.Description, post.Content, authorResponse);
        }
    }
}
