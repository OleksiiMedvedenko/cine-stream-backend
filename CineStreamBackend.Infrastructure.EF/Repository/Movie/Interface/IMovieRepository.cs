using Models.DaoModels.Categories.Movie;

namespace CineStreamBackend.Infrastructure.EF.Repository.Movie.Interface
{
    public interface IMovieRepository
    {
        Task<MovieDao> GetMovieByIdAsync(int movieId);
        Task<List<MovieDao>> GetMoviesByTitleAsync(string title);
        Task<List<MovieDao>> GetMoviesByDescriptionAsync(string description);
        Task<List<MovieDao>> GetMoviesAsync();
        Task<List<MovieDao>> GetMoviesByGenresAsync(List<int> genreIds);
    }
}
