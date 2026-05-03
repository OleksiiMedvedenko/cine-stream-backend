using CineStreamBackend.Infrastructure.EF.DbContextConfig;
using CineStreamBackend.Infrastructure.EF.Repository.Genre.Interface;
using Microsoft.EntityFrameworkCore;
using Models.DaoModels.Genre;

namespace CineStreamBackend.Infrastructure.EF.Repository.Genre
{
    public class GenreRepository : IGenreRepository
    {
        public AppDbContext _context;

        public GenreRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<GenreDao> GetGenreByIdAsync(int genreId)
        {
            return await _context.Genres.FirstOrDefaultAsync(x => x.GenreId == genreId);
        }

        public Task<List<GenreDao>> GetGenresAsync()
        {
            return _context.Genres.ToListAsync();
        }
    }
}
