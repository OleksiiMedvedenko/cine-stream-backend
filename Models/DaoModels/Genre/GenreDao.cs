using System.ComponentModel.DataAnnotations;

namespace Models.DaoModels.Genre
{
    public class GenreDao
    {
        [Key]
        public int GenreId { get; set; }
        [Required]
        public string GenreName { get; set; }

        public virtual ICollection<MovieGenreDao> MovieGenres { get; set; } = new List<MovieGenreDao>();
    }
}
