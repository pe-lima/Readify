using Microsoft.AspNetCore.Mvc;
using Readify.Application.Interfaces;

namespace Readify.API.Controllers
{
    [ApiController]
    [Tags("genres")]
    [Route("api/[controller]")]
    public class GenresController(IGenreService Service) : ControllerBase
    {

        [HttpGet]
        public async Task<IActionResult> GetGenres()
        {
            try
            {
                return Ok(Service.GetAllGenres());
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
