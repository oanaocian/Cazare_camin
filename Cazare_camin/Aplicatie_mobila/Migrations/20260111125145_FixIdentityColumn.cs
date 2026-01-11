using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cazare_camin.Migrations
{
    /// <inheritdoc />
    public partial class FixIdentityColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LocuriTotale",
                table: "Camine",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LocuriTotale",
                table: "Camine");
        }
    }
}
