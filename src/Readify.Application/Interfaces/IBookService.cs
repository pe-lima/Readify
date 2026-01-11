using Readify.Application.Dtos.Requests;
using Readify.Application.Dtos.Response;

namespace Readify.Application.Interfaces
{
    public interface IBookService
    {
        BookResponse AddBook(CreateBookRequest request);

        IEnumerable<BookResponse> GetAllBooks();

        BookResponse? GetBookById(Guid id);

        void UpdateBook(Guid id, UpdateBookRequest request);

        void DeleteBook(Guid id);
    }
}
