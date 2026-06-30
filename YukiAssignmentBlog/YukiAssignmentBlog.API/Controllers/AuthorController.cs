using Microsoft.AspNetCore.Mvc;
using YukiAssignmentBlog.Application.DTOs;
using YukiAssignmentBlog.Application.Interfaces;
using YukiAssignmentBlog.Application.Queries;

namespace YukiAssignmentBlog.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthorController : ControllerBase
    {
        private readonly IQueryHandler<GetAllAuthorsQuery, IReadOnlyList<AuthorResponse>> _getAllAuthorsHandler;

        public AuthorController(IQueryHandler<GetAllAuthorsQuery, IReadOnlyList<AuthorResponse>> getAllAuthorsHandler)
        {
            _getAllAuthorsHandler = getAllAuthorsHandler;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _getAllAuthorsHandler.HandleAsync(new GetAllAuthorsQuery());
            return Ok(result);
        }
    }
}
