namespace Readify.Application.Dtos.Requests
{
    public sealed record CreateBookRequest
    {
        public string? Title { get; init; }
        public string? Author { get; init; }
        public string? Genre { get; init; }
        public decimal Price { get; init; }
        public int Stock { get; init; }
    }
}
