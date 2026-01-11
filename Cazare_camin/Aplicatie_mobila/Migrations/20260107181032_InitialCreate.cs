using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cazare_camin.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Camine",
                columns: table => new
                {
                    CaminId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeCamin = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Adresa = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Camine", x => x.CaminId);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    StudentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nume = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Prenume = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.StudentId);
                });

            migrationBuilder.CreateTable(
                name: "Camere",
                columns: table => new
                {
                    CameraId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaminId = table.Column<int>(type: "int", nullable: false),
                    NumarCamera = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Etaj = table.Column<int>(type: "int", nullable: false),
                    Capacitate = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Camere", x => x.CameraId);
                    table.ForeignKey(
                        name: "FK_Camere_Camine_CaminId",
                        column: x => x.CaminId,
                        principalTable: "Camine",
                        principalColumn: "CaminId");
                });

            migrationBuilder.CreateTable(
                name: "Aplicari",
                columns: table => new
                {
                    AplicareId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    DataAplicare = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PreferintaCaminId = table.Column<int>(type: "int", nullable: false),
                    PreferintaEtaj = table.Column<int>(type: "int", nullable: true),
                    Observatii = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aplicari", x => x.AplicareId);
                    table.ForeignKey(
                        name: "FK_Aplicari_Camine_PreferintaCaminId",
                        column: x => x.PreferintaCaminId,
                        principalTable: "Camine",
                        principalColumn: "CaminId");
                    table.ForeignKey(
                        name: "FK_Aplicari_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Alocari",
                columns: table => new
                {
                    AlocareId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AplicareId = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    CameraId = table.Column<int>(type: "int", nullable: false),
                    DataAlocare = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataStart = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DataSfarsit = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ObservatiiAdmin = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alocari", x => x.AlocareId);
                    table.ForeignKey(
                        name: "FK_Alocari_Aplicari_AplicareId",
                        column: x => x.AplicareId,
                        principalTable: "Aplicari",
                        principalColumn: "AplicareId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Alocari_Camere_CameraId",
                        column: x => x.CameraId,
                        principalTable: "Camere",
                        principalColumn: "CameraId");
                    table.ForeignKey(
                        name: "FK_Alocari_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId");
                });

            migrationBuilder.CreateTable(
                name: "Plati",
                columns: table => new
                {
                    PlataId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AlocareId = table.Column<int>(type: "int", nullable: false),
                    DataPlata = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Suma = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Metoda = table.Column<int>(type: "int", nullable: false),
                    Luna = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plati", x => x.PlataId);
                    table.ForeignKey(
                        name: "FK_Plati_Alocari_AlocareId",
                        column: x => x.AlocareId,
                        principalTable: "Alocari",
                        principalColumn: "AlocareId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Alocari_AplicareId",
                table: "Alocari",
                column: "AplicareId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Alocari_CameraId",
                table: "Alocari",
                column: "CameraId");

            migrationBuilder.CreateIndex(
                name: "IX_Alocari_StudentId",
                table: "Alocari",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Aplicari_PreferintaCaminId",
                table: "Aplicari",
                column: "PreferintaCaminId");

            migrationBuilder.CreateIndex(
                name: "IX_Aplicari_StudentId",
                table: "Aplicari",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Camere_CaminId",
                table: "Camere",
                column: "CaminId");

            migrationBuilder.CreateIndex(
                name: "IX_Plati_AlocareId",
                table: "Plati",
                column: "AlocareId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Plati");

            migrationBuilder.DropTable(
                name: "Alocari");

            migrationBuilder.DropTable(
                name: "Aplicari");

            migrationBuilder.DropTable(
                name: "Camere");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Camine");
        }
    }
}
