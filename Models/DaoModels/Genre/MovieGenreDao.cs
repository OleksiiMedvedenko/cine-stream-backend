using Models.DaoModels.Categories.Movie;

namespace Models.DaoModels.Genre
{
    public class MovieGenreDao
    {
        public int MovieId { get; set; }
        public MovieDao Movie { get; set; }

        public int GenreId { get; set; }
        public GenreDao Genre { get; set; }
    }
}
