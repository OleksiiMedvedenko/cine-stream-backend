using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineStreamBackend.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMovieModel2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DaoGenre_Movies_DaoMovieMovieId",
                table: "DaoGenre");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DaoGenre",
                table: "DaoGenre");

            migrationBuilder.DropIndex(
                name: "IX_DaoGenre_DaoMovieMovieId",
                table: "DaoGenre");

            migrationBuilder.DropColumn(
                name: "DaoMovieMovieId",
                table: "DaoGenre");

            migrationBuilder.RenameTable(
                name: "DaoGenre",
                newName: "Genres");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Genres",
                table: "Genres",
                column: "GenreId");

            migrationBuilder.CreateTable(
                name: "MovieGenres",
                columns: table => new
                {
                    MovieId = table.Column<int>(type: "int", nullable: false),
                    GenreId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovieGenres", x => new { x.MovieId, x.GenreId });
                    table.ForeignKey(
                        name: "FK_MovieGenres_Genres_GenreId",
                        column: x => x.GenreId,
                        principalTable: "Genres",
                        principalColumn: "GenreId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MovieGenres_Movies_MovieId",
                        column: x => x.MovieId,
                        principalTable: "Movies",
                        principalColumn: "MovieId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MovieGenres_GenreId",
                table: "MovieGenres",
                column: "GenreId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MovieGenres");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Genres",
                table: "Genres");

            migrationBuilder.RenameTable(
                name: "Genres",
                newName: "DaoGenre");

            migrationBuilder.AddColumn<int>(
                name: "DaoMovieMovieId",
                table: "DaoGenre",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_DaoGenre",
                table: "DaoGenre",
                column: "GenreId");

            migrationBuilder.CreateIndex(
                name: "IX_DaoGenre_DaoMovieMovieId",
                table: "DaoGenre",
                column: "DaoMovieMovieId");

            migrationBuilder.AddForeignKey(
                name: "FK_DaoGenre_Movies_DaoMovieMovieId",
                table: "DaoGenre",
                column: "DaoMovieMovieId",
                principalTable: "Movies",
                principalColumn: "MovieId");
        }
    }
}
