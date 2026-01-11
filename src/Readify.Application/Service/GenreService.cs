using Readify.Application.Interfaces;
using Readify.Domain.Constants;

namespace Readify.Application.Service
{
    public sealed record GenreService : IGenreService
    {
        public IEnumerable<string> GetAllGenres()
        {
            return GenresConstants.AllGenres;
        }
    }
}
