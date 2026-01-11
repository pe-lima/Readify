namespace Readify.Domain.Exceptions
{
    public static class ExceptionMessages
    {
        public static string GetNullOrEmptyMessage(string parameterName) => $"{parameterName} cannot be null or empty.";

        public const string INVALID_BOOK_TITLE = "Book title must be between 2 and 120 characters long.";
        public const string INVALID_BOOK_AUTHOR = "Book author must be between 2 and 120 characters long.";
        public const string GENRE_NOT_FOUND = "The specified genre does not exist.";
        public const string INVALID_BOOK_PRICE = "Book price must be greater than zero.";
        public const string INVALID_BOOK_STOCk = "Book stock must be greater than zero.";
        public const string DUPLICATE_UNIQUE_PARAMETERS = "Author and title must be unique.";
        public const string ENTITY_NOT_FOUND = "The requested entity was not found.";

    }
}
