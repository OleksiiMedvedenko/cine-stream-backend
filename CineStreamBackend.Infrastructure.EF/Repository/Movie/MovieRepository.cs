using CineStreamBackend.Infrastructure.EF.DbContextConfig;
using CineStreamBackend.Infrastructure.EF.Repository.Movie.Interface;
using Microsoft.EntityFrameworkCore;
using Models.DaoModels.Categories.Movie;

namespace CineStreamBackend.Infrastructure.EF.Repository.Movie
{
    public class MovieRepository : IMovieRepository
    {
        public AppDbContext _context;

        public MovieRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<MovieDao> GetMovieByIdAsync(int movieId)
        {
            return await _context.Movies
                .Include(x => x.MovieGenres)
                .FirstOrDefaultAsync(x => x.MovieId == movieId);
        }

        public async Task<List<MovieDao>> GetMoviesByDescriptionAsync(string description)
        {
            return await _context.Movies
                .Include(x => x.MovieGenres)
                .Where(x => x.Description
                .Contains(description))
                .ToListAsync();
        }

        public async Task<List<MovieDao>> GetMoviesByTitleAsync(string title)
        {
            return await _context.Movies
                .Include(x => x.MovieGenres)
                .Where(x => x.Title.Contains(title)).ToListAsync();
        }

        public async Task<List<MovieDao>> GetMoviesAsync()
        {
            return await _context.Movies
                .Include(x => x.MovieGenres)
                .ToListAsync();
        }

        public async Task<List<MovieDao>> GetMoviesByGenresAsync(List<int> genreIds)
        {
            return await _context.Movies
                .Include(m => m.MovieGenres) 
                .Where(m => m.MovieGenres.Any(mg => genreIds.Contains(mg.GenreId)))
                .ToListAsync();
        }
    }
}
