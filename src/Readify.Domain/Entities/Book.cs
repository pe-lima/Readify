using Readify.Domain.Constants;
using Readify.Domain.Exceptions;

namespace Readify.Domain.Entities
{
    public class Book : BaseEntity
    {
        public string? Title { get; private set; }
        public string? Author { get; private set; }
        public string? Genre { get; private set; }
        public decimal Price { get; private set; }
        public int Stock { get; private set; }


        public Book(string? title, string? author, string? genre, decimal price, int stock) : base()
        {
            SetTitle(title);
            SetAuthor(author);
            SetGenre(genre);
            SetPrice(price);
            SetStock(stock);
        }

        private void SetTitle(string? title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentNullException(ExceptionMessages.GetNullOrEmptyMessage(nameof(Title)));
            }

            if (title.Length < 2 || title.Length > 120)
            {
                throw new ArgumentException(ExceptionMessages.INVALID_BOOK_TITLE);
            }

            Title = title;
        }
        private void SetAuthor(string? author)
        {
            if (string.IsNullOrWhiteSpace(author))
            {
                throw new ArgumentNullException(ExceptionMessages.GetNullOrEmptyMessage(nameof(Author)));
            }

            if (author.Length < 2 || author.Length > 120)
            {
                throw new ArgumentException(ExceptionMessages.INVALID_BOOK_AUTHOR);
            }

            Author = author;
        }
        private void SetGenre(string? genre)
        {
            if (string.IsNullOrWhiteSpace(genre))
            {
                throw new ArgumentNullException(ExceptionMessages.GetNullOrEmptyMessage(nameof(Genre)));
            }

            if (!GenresConstants.AllGenres.Contains(genre))
            {
                throw new ArgumentException(ExceptionMessages.GENRE_NOT_FOUND);
            }
            Genre = genre;
        }
        private void SetPrice(decimal price)
        {
            if (price <= 0)
            {
                throw new ArgumentException(ExceptionMessages.INVALID_BOOK_PRICE);
            }

            Price = price;
        }
        private void SetStock(int stock)
        {
            if (stock < 0)
            {
                throw new ArgumentException(ExceptionMessages.INVALID_BOOK_STOCk);
            }

            Stock = stock;
        }
        public void UpdateBook(string? title, string? author, string? genre, decimal? price, int? stock)
        {
            if (!string.IsNullOrWhiteSpace(title) && !string.Equals(Title, title))
            {
                SetTitle(title);
            }

            if (!string.IsNullOrWhiteSpace(author) && !string.Equals(Author, author))
            {
                SetAuthor(author);
            }

            if (!string.IsNullOrWhiteSpace(genre) && !string.Equals(Genre, genre))
            {
                SetGenre(genre);
            }

            if (price.HasValue && price.Value != Price)
            {
                SetPrice(price.Value);
            }

            if (stock.HasValue && stock.Value != Stock)
            {
                SetStock(stock.Value);
            }

            UpdatedAt = DateTime.UtcNow;
        }
    }
}
