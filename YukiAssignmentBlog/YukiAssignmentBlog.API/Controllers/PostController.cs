using Microsoft.AspNetCore.Mvc;
using YukiAssignmentBlog.Application.Commands;
using YukiAssignmentBlog.Application.DTOs;
using YukiAssignmentBlog.Application.Interfaces;
using YukiAssignmentBlog.Application.Queries;

namespace YukiAssignmentBlog.API.Controllers
{
    /// <summary>
    /// Handles blog post creation and retrieval.
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public class PostController : ControllerBase
    {
        private readonly ICommandHandler<CreatePostCommand, PostResponse> _createPostHandler;
        private readonly IQueryHandler<GetPostByIdQuery, PostResponse?> _getPostByIdHandler;

        /// <summary>
        /// Initializes a new instance of the <see cref="PostController"/> class.
        /// </summary>
        /// <param name="createPostHandler">Handler that creates a new post.</param>
        /// <param name="getPostByIdHandler">Handler that retrieves a post by its ID.</param>
        public PostController(
            ICommandHandler<CreatePostCommand, PostResponse> createPostHandler,
            IQueryHandler<GetPostByIdQuery, PostResponse?> getPostByIdHandler)
        {
            _createPostHandler = createPostHandler;
            _getPostByIdHandler = getPostByIdHandler;
        }

        /// <summary>
        /// Creates a new blog post.
        /// </summary>
        /// <param name="request">The post creation request containing author ID, title, description, and content.</param>
        /// <response code="201">Post created successfully. Returns the new post object.</response>
        /// <response code="400">Bad request. Typically indicates the author ID does not exist.</response>
        [HttpPost]
        [ProducesResponseType(typeof(PostResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreatePostRequest request)
        {
            var command = new CreatePostCommand(request.AuthorId, request.Title, request.Description, request.Content);

            try
            {
                var result = await _createPostHandler.HandleAsync(command);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Retrieves a blog post by its ID.
        /// </summary>
        /// <param name="id">The unique identifier of the post.</param>
        /// <param name="includeAuthor">Optional. If true, includes the author details in the response.</param>
        /// <response code="200">Post found. Returns the post object.</response>
        /// <response code="404">Post not found.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(PostResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id, [FromQuery] bool includeAuthor = false)
        {
            var query = new GetPostByIdQuery(id, includeAuthor);
            var result = await _getPostByIdHandler.HandleAsync(query);

            if (result is null)
                return NotFound();

            return Ok(result);
        }
    }
}
