using CineStreamBackend.Core.Services.DataServices.Movie.Interface;
using Microsoft.AspNetCore.Mvc;
using Models.DtoModels.Categories.Movie;
using Models.Response;

namespace CineStreamBackend.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieController : ControllerBase
    {
        private readonly ILogger<MovieController> _logger;
        private readonly IMovieService _movieService;

        public MovieController(ILogger<MovieController> logger, IMovieService movieService)
        {
            _logger = logger;
            _movieService = movieService;
        }

        [HttpGet("GetMovies")]
        public async Task<ActionResult<ApiResponse<MovieDto>>> GetMovies()
        {
            _logger.LogInformation($"[HttpGet GetMovies]: start");
            try
            {
                return Ok(await _movieService.GetMoviesAsync());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[HttpGet GetMovies] - {ex.Message}");
                return StatusCode(500, $"An unexpected error occurred : {ex.Message}. Please try again later.");
            }
        }

        [HttpGet("GetMoviesByTitle/{title}")]
        public async Task<ActionResult<ApiResponse<MovieDto>>> GetMoviesByTitle(string? title)
        {
            _logger.LogInformation($"[HttpGet GetMoviesByTitle]: start");
            try
            {
                return Ok(await _movieService.GetMoviesByTitleAsync(title));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[HttpGet GetMoviesByTitle] - {ex.Message}");
                return StatusCode(500, $"An unexpected error occurred : {ex.Message}. Please try again later.");
            }
        }

        [HttpGet("GetMoviesByDescription/{description}")]
        public async Task<ActionResult<ApiResponse<MovieDto>>> GetMoviesByDescription(string? description)
        {
            _logger.LogInformation($"[HttpGet GetMoviesByDescription]: start");
            try
            {
                return Ok(await _movieService.GetMoviesByDescriptionAsync(description));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[HttpGet GetMoviesByDescription] - {ex.Message}");
                return StatusCode(500, $"An unexpected error occurred : {ex.Message}. Please try again later.");
            }
        }

        [HttpGet("GetMovieById/{movieId}")]
        public async Task<ActionResult<ApiResponse<MovieDto>>> GetMovieById(int? movieId)
        {
            _logger.LogInformation($"[HttpGet GetMoviesByDescription]: start");
            try
            {
                return Ok(await _movieService.GetMovieByIdAsync(movieId));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[HttpGet GetMovieById] - {ex.Message}");
                return StatusCode(500, $"An unexpected error occurred : {ex.Message}. Please try again later.");
            }
        }

        [HttpGet("GetMoviesByGenres")]
        public async Task<ActionResult<ApiResponse<List<MovieDto>>>> GetMoviesByGenres([FromQuery] List<int> genresIds)
        {
            _logger.LogInformation($"[HttpGet GetMoviesByGenres]: start");
            try
            {
                return Ok(await _movieService.GetMoviesByGenresAsync(genresIds));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[HttpGet GetMoviesByGenres] - {ex.Message}");
                return StatusCode(500, $"An unexpected error occurred : {ex.Message}. Please try again later.");
            }
        }
    }
}
