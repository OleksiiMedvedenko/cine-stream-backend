namespace Models.DtoModels.Genre
{
    public class GenreDto
    {
        public int GenreId { get; set; }
        public string? GenreName { get; set; }

        public virtual ICollection<MovieGenreDto> MovieGenres { get; set; } = new List<MovieGenreDto>();
    }
}
