using Moq;
using YukiAssignmentBlog.Application.Commands;
using YukiAssignmentBlog.Domain.Entities;
using YukiAssignmentBlog.Domain.Ports;

namespace YukiAssignmentBlog.Tests.Unit
{
    public class CreatePostCommandHandlerTests
    {
        private readonly Mock<IPostRepository> _postRepoMock = new();
        private readonly Mock<IAuthorRepository> _authorRepoMock = new();
        private readonly CreatePostCommandHandler _handler;

        public CreatePostCommandHandlerTests()
        {
            _handler = new CreatePostCommandHandler(_postRepoMock.Object, _authorRepoMock.Object);
        }

        [Fact]
        public async Task HandleAsync_AuthorExists_CreatesPostAndReturnsResponse()
        {
            // Arrange
            const int authorId = 1;
            var command = new CreatePostCommand(authorId, "Test Title", "Test Description", "Test Content");

            _authorRepoMock.Setup(r => r.ExistsAsync(authorId)).ReturnsAsync(true);
            _postRepoMock.Setup(r => r.CreateAsync(It.IsAny<Post>()))
                .ReturnsAsync((Post p) => { p.Id = 42; return p; });

            // Act
            var result = await _handler.HandleAsync(command);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(42, result.Id);
            Assert.Equal(authorId, result.AuthorId);
            Assert.Equal("Test Title", result.Title);
            Assert.Equal("Test Description", result.Description);
            Assert.Equal("Test Content", result.Content);
            Assert.Null(result.Author); // create does not populate the author

            _postRepoMock.Verify(r => r.CreateAsync(It.IsAny<Post>()), Times.Once);
        }

        [Fact]
        public async Task HandleAsync_AuthorDoesNotExist_ThrowsArgumentExceptionAndDoesNotCreate()
        {
            // Arrange
            const int authorId = 99;
            var command = new CreatePostCommand(authorId, "Title", "Desc", "Content");

            _authorRepoMock.Setup(r => r.ExistsAsync(authorId)).ReturnsAsync(false);

            // Act + Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _handler.HandleAsync(command));

            _postRepoMock.Verify(r => r.CreateAsync(It.IsAny<Post>()), Times.Never);
        }
    }
}
