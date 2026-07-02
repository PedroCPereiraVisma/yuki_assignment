using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Xml.Linq;
using YukiAssignmentBlog.Application.DTOs;

namespace YukiAssignmentBlog.Tests.Integration
{
    [Collection("Integration")]
    public class XmlSerializationTests(BlogApiFactory factory) : IntegrationTestBase(factory)
    {
        private static HttpRequestMessage XmlRequest(HttpMethod method, string url)
        {
            var request = new HttpRequestMessage(method, url);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml"));
            return request;
        }

        [Fact]
        public async Task GetAuthors_AcceptXml_ReturnsXml()
        {
            // Arrange
            await SeedAuthorAsync("John", "Browning");

            // Act
            var response = await Client.SendAsync(XmlRequest(HttpMethod.Get, "/author"));

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("application/xml", response.Content.Headers.ContentType?.MediaType);

            var body = await response.Content.ReadAsStringAsync();
            var doc = XDocument.Parse(body); // throws if the payload is not valid XML
            Assert.Contains("Browning", doc.ToString());
        }

        [Fact]
        public async Task GetPost_AcceptXml_ReturnsXml()
        {
            // Arrange
            var author = await SeedAuthorAsync();
            var created = await (await Client.PostAsJsonAsync("/post",
                new CreatePostRequest(author.Id, "Xml Title Post", "Xml Desc", "Xml Content")))
                .Content.ReadFromJsonAsync<PostResponse>();

            // Act
            var response = await Client.SendAsync(XmlRequest(HttpMethod.Get, $"/post/{created!.Id}"));

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("application/xml", response.Content.Headers.ContentType?.MediaType);

            var body = await response.Content.ReadAsStringAsync();
            var doc = XDocument.Parse(body);
            Assert.Contains("Xml Title Post", doc.ToString());
        }

        [Fact]
        public async Task CreatePost_AcceptXml_ReturnsXmlBody()
        {
            // Arrange
            var author = await SeedAuthorAsync();
            var request = XmlRequest(HttpMethod.Post, "/post");
            request.Content = JsonContent.Create(new CreatePostRequest(author.Id, "New Post Title", "Desc", "Content"));

            // Act
            var response = await Client.SendAsync(request);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.Equal("application/xml", response.Content.Headers.ContentType?.MediaType);

            var body = await response.Content.ReadAsStringAsync();
            var doc = XDocument.Parse(body);
            Assert.Contains("New Post Title", doc.ToString());
        }
    }
}
