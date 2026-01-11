using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cazare_camin.Migrations
{
    /// <inheritdoc />
    public partial class AddFacultateSiAnStudiuLaStudent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AnStudiu",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Facultate",
                table: "Students",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AnStudiu",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "Facultate",
                table: "Students");
        }
    }
}
