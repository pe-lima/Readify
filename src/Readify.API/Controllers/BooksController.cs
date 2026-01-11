using Microsoft.AspNetCore.Mvc;
using Readify.Application.Dtos.Requests;
using Readify.Application.Dtos.Response;
using Readify.Application.Interfaces;

namespace Readify.API.Controllers
{
    [ApiController]
    [Tags("books")]
    [Route("api/[controller]")]

    public class BooksController(IBookService Service) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetBooks()
        {
            try
            {
                var books = Service.GetAllBooks();
                if (books.Any())
                    return Ok(books);

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetBookById([FromRoute] Guid id)
        {
            try
            {
                var book = Service.GetBookById(id);
                if (book is null)
                    return NoContent();

                return Ok(book);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult DeleteBook([FromRoute] Guid id)
        {
            try
            {
                Service.DeleteBook(id);

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult UpdateBook([FromRoute] Guid id, [FromBody] UpdateBookRequest request)
        {
            try
            {
                Service.UpdateBook(id, request);

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(BookResponse))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult CreateBook(CreateBookRequest request)
        {
            try
            {
                var bookCreated = Service.AddBook(request);

                return CreatedAtAction(nameof(CreateBook), bookCreated);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
                throw;
            }
        }
    }
}
