using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineStreamBackend.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMovieModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DaoGenre",
                columns: table => new
                {
                    GenreId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GenreName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DaoMovieMovieId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DaoGenre", x => x.GenreId);
                    table.ForeignKey(
                        name: "FK_DaoGenre_Movies_DaoMovieMovieId",
                        column: x => x.DaoMovieMovieId,
                        principalTable: "Movies",
                        principalColumn: "MovieId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DaoGenre_DaoMovieMovieId",
                table: "DaoGenre",
                column: "DaoMovieMovieId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DaoGenre");
        }
    }
}
