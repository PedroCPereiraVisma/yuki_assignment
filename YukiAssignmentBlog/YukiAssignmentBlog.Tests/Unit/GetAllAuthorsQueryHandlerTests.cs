using Moq;
using YukiAssignmentBlog.Application.Queries;
using YukiAssignmentBlog.Domain.Entities;
using YukiAssignmentBlog.Domain.Ports;

namespace YukiAssignmentBlog.Tests.Unit
{
    public class GetAllAuthorsQueryHandlerTests
    {
        private readonly Mock<IAuthorRepository> _authorRepoMock = new();
        private readonly GetAllAuthorsQueryHandler _handler;

        public GetAllAuthorsQueryHandlerTests()
        {
            _handler = new GetAllAuthorsQueryHandler(_authorRepoMock.Object);
        }

        [Fact]
        public async Task HandleAsync_AuthorsExist_ReturnsMappedResponses()
        {
            // Arrange
            var authors = new List<Author>
            {
                new() { Id = 1, Name = "Oliver", Surname = "Winschester" },
                new() { Id = 2, Name = "Eugene",   Surname = "Stoner" }
            };

            _authorRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(authors);

            // Act
            var result = await _handler.HandleAsync(new GetAllAuthorsQuery());

            // Assert
            Assert.Equal(2, result.Count);

            Assert.Equal(1, result[0].Id);
            Assert.Equal("Oliver", result[0].Name);
            Assert.Equal("Winschester", result[0].Surname);

            Assert.Equal(2, result[1].Id);
            Assert.Equal("Eugene", result[1].Name);
            Assert.Equal("Stoner", result[1].Surname);
        }

        [Fact]
        public async Task HandleAsync_NoAuthors_ReturnsEmptyList()
        {
            // Arrange
            _authorRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync([]);

            // Act
            var result = await _handler.HandleAsync(new GetAllAuthorsQuery());

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }
    }
}
