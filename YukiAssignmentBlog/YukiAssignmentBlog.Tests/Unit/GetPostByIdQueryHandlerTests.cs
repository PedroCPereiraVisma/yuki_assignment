using Moq;
using YukiAssignmentBlog.Application.Queries;
using YukiAssignmentBlog.Domain.Entities;
using YukiAssignmentBlog.Domain.Ports;

namespace YukiAssignmentBlog.Tests.Unit
{
    public class GetPostByIdQueryHandlerTests
    {
        private readonly Mock<IPostRepository> _postRepoMock = new();
        private readonly GetPostByIdQueryHandler _handler;

        public GetPostByIdQueryHandlerTests()
        {
            _handler = new GetPostByIdQueryHandler(_postRepoMock.Object);
        }

        [Fact]
        public async Task HandleAsync_PostNotFound_ReturnsNull()
        {
            // Arrange
            _postRepoMock.Setup(r => r.GetByIdAsync(999, false)).ReturnsAsync((Post?)null);

            // Act
            var result = await _handler.HandleAsync(new GetPostByIdQuery(999));

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task HandleAsync_PostFoundWithoutIncludeAuthor_ReturnsPostWithNullAuthor()
        {
            // Arrange
            var post = new Post
            {
                Id = 1,
                AuthorId = 7,
                Title = "Title",
                Description = "Description",
                Content = "Content"
            };
            _postRepoMock.Setup(r => r.GetByIdAsync(1, false)).ReturnsAsync(post);

            // Act
            var result = await _handler.HandleAsync(new GetPostByIdQuery(1));

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal(7, result.AuthorId);
            Assert.Equal("Title", result.Title);
            Assert.Null(result.Author);
        }

        [Fact]
        public async Task HandleAsync_IncludeAuthorAndAuthorLoaded_ReturnsPostWithAuthor()
        {
            // Arrange
            var post = new Post
            {
                Id = 1,
                AuthorId = 7,
                Title = "Title",
                Description = "Description",
                Content = "Content",
                Author = new Author { Id = 7, Name = "Annie", Surname = "Oakley" }
            };
            _postRepoMock.Setup(r => r.GetByIdAsync(1, true)).ReturnsAsync(post);

            // Act
            var result = await _handler.HandleAsync(new GetPostByIdQuery(1, IncludeAuthor: true));

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Author);
            Assert.Equal(7, result.Author.Id);
            Assert.Equal("Annie", result.Author.Name);
            Assert.Equal("Oakley", result.Author.Surname);
        }

        [Fact]
        public async Task HandleAsync_IncludeAuthorButAuthorNotLoaded_ReturnsPostWithNullAuthor()
        {
            // Arrange: caller asked for the author, but the repo returned a post
            // whose Author navigation was not populated.
            var post = new Post
            {
                Id = 1,
                AuthorId = 7,
                Title = "Title",
                Description = "Description",
                Content = "Content",
                Author = null!
            };
            _postRepoMock.Setup(r => r.GetByIdAsync(1, true)).ReturnsAsync(post);

            // Act
            var result = await _handler.HandleAsync(new GetPostByIdQuery(1, IncludeAuthor: true));

            // Assert
            Assert.NotNull(result);
            Assert.Null(result.Author);
        }
    }
}
