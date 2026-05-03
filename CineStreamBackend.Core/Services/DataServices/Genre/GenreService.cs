using AutoMapper;
using CineStreamBackend.Core.Services.DataServices.Genre.Interface;
using CineStreamBackend.Infrastructure.EF.Repository.Genre.Interface;
using Models.DtoModels.Genre;
using Models.Enums;
using Models.Response;

namespace CineStreamBackend.Core.Services.DataServices.Genre
{
    public class GenreService : IGenreService
    {
        private readonly IGenreRepository _genreRepository;
        readonly IMapper _mapper;

        public GenreService(IGenreRepository genreRepository, IMapper mapper)
        {
            _genreRepository = genreRepository;
            _mapper = mapper;
        }

        #region Get Methods
        public async Task<ApiResponse<GenreDto>> GetGenreByIdAsync(int? genreId)
        {
            if (genreId == null)
            {
                return new ApiResponse<GenreDto>()
                {
                    Data = new GenreDto(),
                    Succeeded = false,
                    Message = "Error in GenreService in method: (GetGenreByIdAsync) - Incorrect [genreId]",
                    Error = ((int)CustomErrors.BadRequest).ToString(),
                };
            }

            var genre = await _genreRepository.GetGenreByIdAsync((int)genreId);

            if (genre == null || genre.GenreId == 0)
            {
                return new ApiResponse<GenreDto>()
                {
                    Data = new GenreDto(),
                    Succeeded = false,
                    Message = $"No genre with id: [{genreId}]",
                    Error = ((int)CustomErrors.NoContent).ToString(),
                };
            }

            return new ApiResponse<GenreDto>()
            {
                Data = _mapper.Map<GenreDto>(genre),
                Succeeded = true
            };
        }

        public async Task<ApiResponse<List<GenreDto>>> GetGenresAsync()
        {
            var genres = await _genreRepository.GetGenresAsync();

            if (!genres.Any())
            {
                return new ApiResponse<List<GenreDto>>()
                {
                    Data = new List<GenreDto>(),
                    Succeeded = false,
                    Message = "There are no genres in the database",
                    Error = ((int)CustomErrors.NoContent).ToString(),
                };
            }

            return new ApiResponse<List<GenreDto>>()
            {
                Data = _mapper.Map<List<GenreDto>>(genres),
                Succeeded = true
            };
        }
        #endregion
    }
}
