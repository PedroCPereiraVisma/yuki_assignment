using Microsoft.AspNetCore.Mvc;
using YukiAssignmentBlog.Application.DTOs;
using YukiAssignmentBlog.Application.Interfaces;
using YukiAssignmentBlog.Application.Queries;

namespace YukiAssignmentBlog.API.Controllers
{
    /// <summary>
    /// Provides read access to blog authors.
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public class AuthorController : ControllerBase
    {
        private readonly IQueryHandler<GetAllAuthorsQuery, IReadOnlyList<AuthorResponse>> _getAllAuthorsHandler;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthorController"/> class.
        /// </summary>
        /// <param name="getAllAuthorsHandler">Handler that retrieves all authors.</param>
        public AuthorController(IQueryHandler<GetAllAuthorsQuery, IReadOnlyList<AuthorResponse>> getAllAuthorsHandler)
        {
            _getAllAuthorsHandler = getAllAuthorsHandler;
        }

        /// <summary>
        /// Retrieves all blog authors.
        /// </summary>
        /// <response code="200">List of authors retrieved successfully.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<AuthorResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _getAllAuthorsHandler.HandleAsync(new GetAllAuthorsQuery());
            return Ok(result);
        }
    }
}
