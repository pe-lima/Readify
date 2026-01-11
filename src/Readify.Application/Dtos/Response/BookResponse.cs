namespace Readify.Application.Dtos.Response
{
    public sealed record BookResponse(
        Guid Id, 
        string? Title,
        string? Author,
        string? Genre,
        decimal Price,
        int Stock,
        DateTime CreatedAt,
        DateTime? UpdatedAt = null);
}
