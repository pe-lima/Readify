using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Readify.Application.Interfaces;

namespace Readify.API.Controllers
{
    [ApiController]
    [Tags("books")]
    [Route("api/[controller]")]
    
    public class BookController(IBookService Service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetBooks()
        {
            return Ok();
        }

        [HttpGet("genres")]
        public async Task<IActionResult> GetGenres()
        {
            return Ok();
        }
    }
}
