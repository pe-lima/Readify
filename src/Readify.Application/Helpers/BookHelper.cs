using Readify.Application.Dtos.Requests;
using Readify.Application.Dtos.Response;
using Readify.Domain.Entities;

namespace Readify.Application.Helpers
{
    public static class BookHelper
    {
        public static Book MapBookDtoToEntity(CreateBookRequest request)
        {
            return new Book(
                request.Title,
                request.Author,
                request.Genre,
                request.Price,
                request.Stock
            );
        }

        public static BookResponse MapBookEntityToDto(Book entity)
        {
            return new BookResponse(
                entity.Id,
                entity.Title,
                entity.Author,
                entity.Genre,
                entity.Price,
                entity.Stock,
                entity.CreatedAt,
                entity.UpdatedAt
            );
        }
    }
}
