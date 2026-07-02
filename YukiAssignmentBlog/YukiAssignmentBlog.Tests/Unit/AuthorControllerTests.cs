using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using YukiAssignmentBlog.API.Controllers;
using YukiAssignmentBlog.Application.DTOs;
using YukiAssignmentBlog.Application.Interfaces;
using YukiAssignmentBlog.Application.Queries;

namespace YukiAssignmentBlog.Tests.Unit
{
    public class AuthorControllerTests
    {
        private readonly Mock<IQueryHandler<GetAllAuthorsQuery, IReadOnlyList<AuthorResponse>>> _getAllHandler = new();
        private readonly AuthorController _controller;

        public AuthorControllerTests()
        {
            _controller = new AuthorController(_getAllHandler.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOkWithAuthors()
        {
            // Arrange
            var authors = new List<AuthorResponse>
            {
                new(1, "Annie", "Oakley"),
                new(2, "Samuel", "Colt")
            };

            _getAllHandler
                .Setup(h => h.HandleAsync(It.IsAny<GetAllAuthorsQuery>()))
                .ReturnsAsync(authors);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(StatusCodes.Status200OK, ok.StatusCode);
            Assert.Same(authors, ok.Value);
        }

        [Fact]
        public async Task GetAll_NoAuthors_ReturnsOkWithEmptyList()
        {
            // Arrange
            _getAllHandler
                .Setup(h => h.HandleAsync(It.IsAny<GetAllAuthorsQuery>()))
                .ReturnsAsync([]);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsAssignableFrom<IReadOnlyList<AuthorResponse>>(ok.Value);
            Assert.Empty(value);
        }
    }
}
