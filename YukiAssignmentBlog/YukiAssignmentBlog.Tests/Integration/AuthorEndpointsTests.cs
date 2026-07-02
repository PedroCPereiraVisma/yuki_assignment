using System.Net;
using System.Net.Http.Json;
using YukiAssignmentBlog.Application.DTOs;

namespace YukiAssignmentBlog.Tests.Integration
{
    [Collection("Integration")]
    public class AuthorEndpointsTests(BlogApiFactory factory) : IntegrationTestBase(factory)
    {
        [Fact]
        public async Task GetAllAuthors_ReturnsSeededAuthors()
        {
            // Arrange
            var author = await SeedAuthorAsync("Samuel", "Colt");

            // Act
            var response = await Client.GetAsync("/author");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var authors = await response.Content.ReadFromJsonAsync<List<AuthorResponse>>();
            Assert.NotNull(authors);
            Assert.Contains(authors, a => a.Id == author.Id && a.Name == "Samuel" && a.Surname == "Colt");
        }

        [Fact]
        public async Task GetAllAuthors_DefaultsToJsonContentType()
        {
            // Act
            var response = await Client.GetAsync("/author");

            // Assert
            Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        }
    }
}
