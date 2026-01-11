using Readify.Application.Dtos.Requests;
using Readify.Application.Dtos.Response;
using Readify.Application.Helpers;
using Readify.Application.Interfaces;
using Readify.Domain.Entities;
using Readify.Domain.Exceptions;

namespace Readify.Application.Service
{
    public sealed record BookService : IBookService
    {
        private static List<Book> Books = new();

        public BookResponse AddBook(CreateBookRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            var entity = BookHelper.MapBookDtoToEntity(request);

            var isDuplicate = Books.Any(b =>
                string.Equals(b.Author, entity.Author, StringComparison.OrdinalIgnoreCase)
                && string.Equals(b.Title, entity.Title, StringComparison.OrdinalIgnoreCase));

            if (isDuplicate)
            {
                throw new InvalidOperationException(ExceptionMessages.DUPLICATE_UNIQUE_PARAMETERS);
            }

            Books.Add(entity);

            return BookHelper.MapBookEntityToDto(entity);
        }

        public void UpdateBook(Guid id, UpdateBookRequest request)
        {
            var book = Books.FirstOrDefault(b => b.Id == id);

            ArgumentNullException.ThrowIfNull(book, ExceptionMessages.ENTITY_NOT_FOUND);

            book.UpdateBook(
                request.Title,
                request.Author,
                request.Genre,
                request.Price,
                request.Stock);
        }

        public void DeleteBook(Guid id)
        {
            var book = Books.FirstOrDefault(b => b.Id == id);

            ArgumentNullException.ThrowIfNull(book, ExceptionMessages.ENTITY_NOT_FOUND);

            Books.Remove(book);
        }

        public IEnumerable<BookResponse> GetAllBooks()
        {
            return Books.Select(BookHelper.MapBookEntityToDto);
        }

        public BookResponse? GetBookById(Guid id)
        {
            var book = Books.FirstOrDefault(b => b.Id == id);

            return book is null ? null : BookHelper.MapBookEntityToDto(book);
        }

    }
}
