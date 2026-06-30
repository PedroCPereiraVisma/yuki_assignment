using Microsoft.AspNetCore.Mvc;
using YukiAssignmentBlog.Application.Commands;
using YukiAssignmentBlog.Application.DTOs;
using YukiAssignmentBlog.Application.Interfaces;
using YukiAssignmentBlog.Application.Queries;

namespace YukiAssignmentBlog.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PostController : ControllerBase
    {
        private readonly ICommandHandler<CreatePostCommand, PostResponse> _createPostHandler;
        private readonly IQueryHandler<GetPostByIdQuery, PostResponse?> _getPostByIdHandler;

        public PostController(
            ICommandHandler<CreatePostCommand, PostResponse> createPostHandler,
            IQueryHandler<GetPostByIdQuery, PostResponse?> getPostByIdHandler)
        {
            _createPostHandler = createPostHandler;
            _getPostByIdHandler = getPostByIdHandler;
        }

        [HttpPost]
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

        [HttpGet("{id:int}")]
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
