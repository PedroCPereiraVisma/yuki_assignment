using YukiAssignmentBlog.Application.DTOs;
using YukiAssignmentBlog.Application.Interfaces;
using YukiAssignmentBlog.Domain.Entities;
using YukiAssignmentBlog.Domain.Ports;

namespace YukiAssignmentBlog.Application.Commands
{
    public class CreatePostCommandHandler : ICommandHandler<CreatePostCommand, PostResponse>
    {
        private readonly IPostRepository _postRepository;
        private readonly IAuthorRepository _authorRepository;

        public CreatePostCommandHandler(
            IPostRepository postRepository,
            IAuthorRepository authorRepository)
        {
            _postRepository = postRepository;
            _authorRepository = authorRepository;
        }

        public async Task<PostResponse> HandleAsync(CreatePostCommand command)
        {
            var authorExists = await _authorRepository.ExistsAsync(command.AuthorId);
            if (!authorExists)
                throw new ArgumentException($"Author with id '{command.AuthorId}' does not exist.");

            var post = new Post
            {
                AuthorId = command.AuthorId,
                Title = command.Title,
                Description = command.Description,
                Content = command.Content
            };

            var created = await _postRepository.CreateAsync(post);

            return new PostResponse(created.Id, created.AuthorId, created.Title, created.Description, created.Content);
        }
    }
}
