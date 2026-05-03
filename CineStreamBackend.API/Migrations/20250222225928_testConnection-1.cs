using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineStreamBackend.API.Migrations
{
    /// <inheritdoc />
    public partial class testConnection1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TEST",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TEST",
                table: "Users");
        }
    }
}
