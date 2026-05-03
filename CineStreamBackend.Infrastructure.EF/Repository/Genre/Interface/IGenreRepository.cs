using Models.DaoModels.Genre;

namespace CineStreamBackend.Infrastructure.EF.Repository.Genre.Interface
{
    public interface IGenreRepository
    {
        Task<List<GenreDao>> GetGenresAsync();
        Task<GenreDao> GetGenreByIdAsync(int genreId);
    }
}
