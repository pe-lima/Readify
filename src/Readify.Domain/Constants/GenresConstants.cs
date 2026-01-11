using System.Collections.Immutable;

namespace Readify.Domain.Constants
{
    public static class GenresConstants
    {
        public static readonly ImmutableList<string> AllGenres = ImmutableList.Create(
            "Science Fiction",
            "Fantasy",
            "Mystery",
            "Thriller",
            "Romance",
            "Horror",
            "Historical Fiction",
            "Non-Fiction",
            "Biography",
            "Self-Help",
            "Young Adult",
            "Children's Literature",
            "Technology"
        );
    }
}
