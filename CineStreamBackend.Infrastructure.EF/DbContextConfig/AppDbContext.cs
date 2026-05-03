using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Models.DaoModels.Categories.Movie;
using Models.DaoModels.Genre;
using Models.DaoModels.Users;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace CineStreamBackend.Infrastructure.EF.DbContextConfig
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> context) : base(context) { }
        private readonly IConfiguration _configuration;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {

            if (!optionsBuilder.IsConfigured)
            {
                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                optionsBuilder.UseSqlServer(connectionString,
                    b => b.MigrationsAssembly("CineStreamBackend.API"));
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MovieGenreDao>()
                .HasKey(mg => new { mg.MovieId, mg.GenreId });

            modelBuilder.Entity<MovieGenreDao>()
                .HasOne(mg => mg.Movie)
                .WithMany(m => m.MovieGenres)
                .HasForeignKey(mg => mg.MovieId);

            modelBuilder.Entity<MovieGenreDao>()
                .HasOne(mg => mg.Genre)
                .WithMany(g => g.MovieGenres)
                .HasForeignKey(mg => mg.GenreId);

            base.OnModelCreating(modelBuilder);
        }

        public DbSet<MovieDao> Movies { get; set; }
        public DbSet<GenreDao> Genres { get; set; }
        public DbSet<MovieGenreDao> MovieGenres { get; set; }
        public DbSet<UserDao> Users { get; set; }
    }
}
