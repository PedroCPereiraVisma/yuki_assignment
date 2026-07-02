using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using YukiAssignmentBlog.Application.DTOs;
using YukiAssignmentBlog.Domain.Entities;
using YukiAssignmentBlog.Infrastructure.Persistence;

namespace YukiAssignmentBlog.Tests.Integration
{
    [Collection("Integration")]
    public class PostEndpointsTests(BlogApiFactory factory) : IntegrationTestBase(factory)
    {
        [Fact]
        public async Task CreatePost_ValidRequest_ReturnsCreated()
        {
            // Arrange
            var author = await SeedAuthorAsync();
            var request = new CreatePostRequest(author.Id, "Integration Title", "Integration Desc", "Integration Content");

            // Act
            var response = await Client.PostAsJsonAsync("/post", request);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.NotNull(response.Headers.Location); // CreatedAtAction sets the Location header

            var post = await response.Content.ReadFromJsonAsync<PostResponse>();
            Assert.NotNull(post);
            Assert.True(post.Id > 0);
            Assert.Equal(author.Id, post.AuthorId);
            Assert.Equal("Integration Title", post.Title);
        }

        [Fact]
        public async Task CreatePost_InvalidAuthor_ReturnsBadRequest()
        {
            // Arrange
            var request = new CreatePostRequest(999999, "Title", "Desc", "Content");

            // Act
            var response = await Client.PostAsJsonAsync("/post", request);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task GetPost_ExistingPost_ReturnsOk()
        {
            // Arrange
            var author = await SeedAuthorAsync();
            var created = await (await Client.PostAsJsonAsync("/post",
                new CreatePostRequest(author.Id, "Get Test", "Desc", "Content")))
                .Content.ReadFromJsonAsync<PostResponse>();

            // Act
            var response = await Client.GetAsync($"/post/{created!.Id}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var post = await response.Content.ReadFromJsonAsync<PostResponse>();
            Assert.Equal("Get Test", post!.Title);
            Assert.Null(post.Author); // no includeAuthor => author not sent
        }

        [Fact]
        public async Task GetPost_WithIncludeAuthor_ReturnsPostAndAuthor()
        {
            // Arrange
            var author = await SeedAuthorAsync("Annie", "Oakley");
            var created = await (await Client.PostAsJsonAsync("/post",
                new CreatePostRequest(author.Id, "Author Test", "Desc", "Content")))
                .Content.ReadFromJsonAsync<PostResponse>();

            // Act
            var response = await Client.GetAsync($"/post/{created!.Id}?includeAuthor=true");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var post = await response.Content.ReadFromJsonAsync<PostResponse>();
            Assert.NotNull(post!.Author);
            Assert.Equal("Annie", post.Author.Name);
            Assert.Equal("Oakley", post.Author.Surname);
        }

        [Fact]
        public async Task GetPost_NotFound_Returns404()
        {
            // Act
            var response = await Client.GetAsync("/post/999999");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
