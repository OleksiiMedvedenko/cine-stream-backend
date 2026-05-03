using Models.DtoModels.Genre;
using Models.Response;

namespace CineStreamBackend.Core.Services.DataServices.Genre.Interface
{
    public interface IGenreService
    {
        Task<ApiResponse<List<GenreDto>>> GetGenresAsync();
        Task<ApiResponse<GenreDto>> GetGenreByIdAsync(int? genreId);
    }
}
