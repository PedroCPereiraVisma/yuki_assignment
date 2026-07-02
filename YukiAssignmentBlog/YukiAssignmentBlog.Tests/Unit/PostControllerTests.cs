using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using YukiAssignmentBlog.API.Controllers;
using YukiAssignmentBlog.Application.Commands;
using YukiAssignmentBlog.Application.DTOs;
using YukiAssignmentBlog.Application.Interfaces;
using YukiAssignmentBlog.Application.Queries;

namespace YukiAssignmentBlog.Tests.Unit
{
    public class PostControllerTests
    {
        private readonly Mock<ICommandHandler<CreatePostCommand, PostResponse>> _createHandler = new();
        private readonly Mock<IQueryHandler<GetPostByIdQuery, PostResponse?>> _getByIdHandler = new();
        private readonly PostController _controller;

        public PostControllerTests()
        {
            _controller = new PostController(_createHandler.Object, _getByIdHandler.Object);
        }

        [Fact]
        public async Task Create_ValidRequest_ReturnsCreatedAtActionWithMappedCommand()
        {
            // Arrange
            var request = new CreatePostRequest(1, "Title", "Desc", "Content");
            var response = new PostResponse(42, 1, "Title", "Desc", "Content");

            CreatePostCommand? captured = null;
            _createHandler
                .Setup(h => h.HandleAsync(It.IsAny<CreatePostCommand>()))
                .Callback<CreatePostCommand>(c => captured = c)
                .ReturnsAsync(response);

            // Act
            var result = await _controller.Create(request);

            // Assert - correct HTTP result shape
            var created = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(StatusCodes.Status201Created, created.StatusCode);
            Assert.Equal(nameof(PostController.GetById), created.ActionName);
            Assert.Equal(42, created.RouteValues!["id"]);
            Assert.Same(response, created.Value);

            // Assert - the request was mapped into the command correctly
            Assert.NotNull(captured);
            Assert.Equal(request.AuthorId, captured.AuthorId);
            Assert.Equal(request.Title, captured.Title);
            Assert.Equal(request.Description, captured.Description);
            Assert.Equal(request.Content, captured.Content);
        }

        [Fact]
        public async Task Create_AuthorDoesNotExist_ReturnsBadRequest()
        {
            // Arrange
            var request = new CreatePostRequest(99, "Title", "Desc", "Content");
            _createHandler
                .Setup(h => h.HandleAsync(It.IsAny<CreatePostCommand>()))
                .ThrowsAsync(new ArgumentException("Author with id '99' does not exist."));

            // Act
            var result = await _controller.Create(request);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(StatusCodes.Status400BadRequest, badRequest.StatusCode);
            Assert.NotNull(badRequest.Value);
        }

        [Fact]
        public async Task GetById_PostExists_ReturnsOkWithPost()
        {
            // Arrange
            var response = new PostResponse(1, 7, "Title", "Desc", "Content");
            _getByIdHandler
                .Setup(h => h.HandleAsync(It.Is<GetPostByIdQuery>(q => q.Id == 1 && q.IncludeAuthor == true)))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetById(1, includeAuthor: true);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(StatusCodes.Status200OK, ok.StatusCode);
            Assert.Same(response, ok.Value);
        }

        [Fact]
        public async Task GetById_PostNotFound_ReturnsNotFound()
        {
            // Arrange
            _getByIdHandler
                .Setup(h => h.HandleAsync(It.IsAny<GetPostByIdQuery>()))
                .ReturnsAsync((PostResponse?)null);

            // Act
            var result = await _controller.GetById(999);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }
    }
}
