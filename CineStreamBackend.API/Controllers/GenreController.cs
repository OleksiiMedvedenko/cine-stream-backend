using CineStreamBackend.Core.Services.DataServices.Genre.Interface;
using Microsoft.AspNetCore.Mvc;
using Models.DtoModels.Genre;
using Models.Response;

namespace CineStreamBackend.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenreController : ControllerBase
    {
        private readonly ILogger<GenreController> _logger;
        private readonly IGenreService _genreService;

        public GenreController(ILogger<GenreController> logger, IGenreService genreService)
        {
            _logger = logger;
            _genreService = genreService;
        }

        [HttpGet("GetGenres")]
        public async Task<ActionResult<ApiResponse<GenreDto>>> GetGenres()
        {
            _logger.LogInformation($"[HttpGet GetGenres]: start");
            try
            {
                return Ok(await _genreService.GetGenresAsync());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[HttpGet GetGenres] - {ex.Message}");
                return StatusCode(500, $"An unexpected error occurred : {ex.Message}. Please try again later.");
            }
        }

        [HttpGet("GetGenreById/{genreId}")]
        public async Task<ActionResult<ApiResponse<GenreDto>>> GetGenreById(int? genreId)
        {
            _logger.LogInformation($"[HttpGet GetGenreById]: start");
            try
            {
                return Ok(await _genreService.GetGenreByIdAsync(genreId));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[HttpGet GetGenreById] - {ex.Message}");
                return StatusCode(500, $"An unexpected error occurred : {ex.Message}. Please try again later.");
            }
        }
    }
}
