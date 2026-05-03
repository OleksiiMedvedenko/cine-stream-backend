using Models.DaoModels.Genre;
using System.ComponentModel.DataAnnotations;

namespace Models.DaoModels.Categories.Movie
{
    public class MovieDao
    {
        [Key]
        public int MovieId { get; set; }
        [Required]
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string? PosterUrl { get; set; }
        public string? VideoUrl { get; set; }

        public virtual ICollection<MovieGenreDao> MovieGenres { get; set; } = new List<MovieGenreDao>();
    }
}
