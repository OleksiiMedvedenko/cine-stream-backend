using Models.DtoModels.Genre;

namespace Models.DtoModels.Categories.Movie
{
    public class MovieDto
    {
        public int MovieId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string? PosterUrl { get; set; }
        public string? VideoUrl { get; set; }

        public virtual ICollection<MovieGenreDto> MovieGenres { get; set; } = new List<MovieGenreDto>();
    }
}
