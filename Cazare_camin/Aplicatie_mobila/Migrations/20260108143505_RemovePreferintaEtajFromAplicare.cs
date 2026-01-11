using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cazare_camin.Migrations
{
    /// <inheritdoc />
    public partial class RemovePreferintaEtajFromAplicare : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PreferintaEtaj",
                table: "Aplicari");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PreferintaEtaj",
                table: "Aplicari",
                type: "int",
                nullable: true);
        }
    }
}
