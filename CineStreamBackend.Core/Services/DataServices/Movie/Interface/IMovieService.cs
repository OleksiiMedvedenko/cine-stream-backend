using Models.DtoModels.Categories.Movie;
using Models.Response;

namespace CineStreamBackend.Core.Services.DataServices.Movie.Interface
{
    public interface IMovieService
    {
        Task<ApiResponse<MovieDto>> GetMovieByIdAsync(int? movieId);
        Task<ApiResponse<List<MovieDto>>> GetMoviesByTitleAsync(string? title);
        Task<ApiResponse<List<MovieDto>>> GetMoviesByDescriptionAsync(string? description);
        Task<ApiResponse<List<MovieDto>>> GetMoviesAsync();
        Task<ApiResponse<List<MovieDto>>> GetMoviesByGenresAsync(List<int> genreIds);
    }
}
