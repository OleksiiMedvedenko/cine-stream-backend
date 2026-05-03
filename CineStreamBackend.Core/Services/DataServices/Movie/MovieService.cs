using AutoMapper;
using CineStreamBackend.Core.Services.DataServices.Movie.Interface;
using CineStreamBackend.Infrastructure.EF.Repository.Movie.Interface;
using Models.DtoModels.Categories.Movie;
using Models.Enums;
using Models.Response;

namespace CineStreamBackend.Core.Services.DataServices.Movie
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;
        readonly IMapper _mapper;

        public MovieService(IMovieRepository movieRepository, IMapper mapper)
        {
            _movieRepository = movieRepository;
            _mapper = mapper;
        }

        #region GetMethods
        public async Task<ApiResponse<MovieDto>> GetMovieByIdAsync(int? movieId)
        {
            if (movieId == null)
            {
                return new ApiResponse<MovieDto>()
                {
                    Data = new MovieDto(),
                    Succeeded = false,
                    Message = "Error in MovieService in method: (GetMovieByIdAsync) - Incorrect [movieId]",
                    Error = ((int)CustomErrors.BadRequest).ToString(),
                };
            }

            var movieData = await _movieRepository.GetMovieByIdAsync((int)movieId);

            if (movieData == null || movieData.MovieId == 0)
            {
                return new ApiResponse<MovieDto>()
                {
                    Data = new MovieDto(),
                    Succeeded = false,
                    Message = $"No movie with id: [{movieId}]",
                    Error = ((int)CustomErrors.NoContent).ToString(),
                };
            }

            return new ApiResponse<MovieDto>()
            {
                Data = _mapper.Map<MovieDto>(movieData),
                Succeeded = true
            };
        }

        public async Task<ApiResponse<List<MovieDto>>> GetMoviesByDescriptionAsync(string? description)
        {
            if (description == null)
            {
                return new ApiResponse<List<MovieDto>>()
                {
                    Data = new List<MovieDto>(),
                    Succeeded = false,
                    Message = "Warning in MovieService in method: (GetMoviesByDescriptionAsync) - the description is possibly NULL",
                    Error = ((int)CustomErrors.BadRequest).ToString(),
                };
            }

            var movies = await _movieRepository.GetMoviesByDescriptionAsync(description);

            if (!movies.Any())
            {
                return new ApiResponse<List<MovieDto>>()
                {
                    Data = new List<MovieDto>(),
                    Succeeded = false,
                    Message = "There are no movies in the database with this description",
                    Error = ((int)CustomErrors.NoContent).ToString(),
                };
            }

            return new ApiResponse<List<MovieDto>>()
            {
                Data = _mapper.Map<List<MovieDto>>(movies),
                Succeeded = true
            };
        }

        public async Task<ApiResponse<List<MovieDto>>> GetMoviesByTitleAsync(string? title)
        {
            if (title == null)
            {
                return new ApiResponse<List<MovieDto>>()
                {
                    Data = new List<MovieDto>(),
                    Succeeded = false,
                    Message = "Warning in MovieService in method: (GetMoviesByTitleAsync) - the title is possibly NULL",
                    Error = ((int)CustomErrors.BadRequest).ToString(),
                };
            }

            var movies = await _movieRepository.GetMoviesByTitleAsync(title);

            if (!movies.Any())
            {
                return new ApiResponse<List<MovieDto>>()
                {
                    Data = new List<MovieDto>(),
                    Succeeded = false,
                    Message = "There are no movies in the database with this title",
                    Error = ((int)CustomErrors.NoContent).ToString(),
                };
            }

            return new ApiResponse<List<MovieDto>>()
            {
                Data = _mapper.Map<List<MovieDto>>(movies),
                Succeeded = true
            };
        }

        public async Task<ApiResponse<List<MovieDto>>> GetMoviesAsync()
        {
            var movies = await _movieRepository.GetMoviesAsync();

            if (!movies.Any())
            {
                return new ApiResponse<List<MovieDto>>()
                {
                    Data = new List<MovieDto>(),
                    Succeeded = false,
                    Message = "There are no movies in the database",
                    Error = ((int)CustomErrors.NoContent).ToString(),
                };
            }

            return new ApiResponse<List<MovieDto>>()
            {
                Data = _mapper.Map<List<MovieDto>>(movies),
                Succeeded = true
            };
        }

        public async Task<ApiResponse<List<MovieDto>>> GetMoviesByGenresAsync(List<int>? genreIds)
        {
            if (genreIds == null || !genreIds.Any())
            {
                return new ApiResponse<List<MovieDto>>()
                {
                    Data = new List<MovieDto>(),
                    Succeeded = false,
                    Message = "Warning in MovieService in method: (GetMoviesByGenresAsync) - no genre ID provided; returning empty list",
                    Error = ((int)CustomErrors.BadRequest).ToString(),
                };
            }

            var movies = await _movieRepository.GetMoviesByGenresAsync(genreIds);

            if (!movies.Any())
            {
                return new ApiResponse<List<MovieDto>>()
                {
                    Data = new List<MovieDto>(),
                    Succeeded = false,
                    Message = "There are no movies in the database with these genres",
                    Error = ((int)CustomErrors.NoContent).ToString(),
                };
            }

            return new ApiResponse<List<MovieDto>>()
            {
                Data = _mapper.Map<List<MovieDto>>(movies),
                Succeeded = true
            };
        }
        #endregion

    }
}
