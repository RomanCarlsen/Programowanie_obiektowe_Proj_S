using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Project.DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Osoby",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ImieNazwisko = table.Column<string>(type: "TEXT", nullable: false),
                    NumerTelefonu = table.Column<string>(type: "TEXT", nullable: false),
                    Discriminator = table.Column<string>(type: "TEXT", maxLength: 13, nullable: false),
                    Rola = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Osoby", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StrefyDostaw",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NazwaStrefy = table.Column<string>(type: "TEXT", nullable: false),
                    Granice = table.Column<string>(type: "TEXT", nullable: false),
                    StawkaZaKm = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StrefyDostaw", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Wiadomosci",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nadawca = table.Column<string>(type: "TEXT", nullable: false),
                    Odbiorca = table.Column<string>(type: "TEXT", nullable: false),
                    Tekst = table.Column<string>(type: "TEXT", nullable: false),
                    GodzinaWyslania = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wiadomosci", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pojazdy",
                columns: table => new
                {
                    IdPojazdu = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Typ = table.Column<int>(type: "INTEGER", nullable: false),
                    NumerRejestracyjny = table.Column<string>(type: "TEXT", nullable: false),
                    PrzypisanyKurierId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pojazdy", x => x.IdPojazdu);
                    table.ForeignKey(
                        name: "FK_Pojazdy_Osoby_PrzypisanyKurierId",
                        column: x => x.PrzypisanyKurierId,
                        principalTable: "Osoby",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Paczki",
                columns: table => new
                {
                    IdPaczki = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Waga = table.Column<double>(type: "REAL", nullable: false),
                    Wymiary = table.Column<string>(type: "TEXT", nullable: false),
                    AdresNadawcy = table.Column<string>(type: "TEXT", nullable: false),
                    AdresOdbiorcy = table.Column<string>(type: "TEXT", nullable: false),
                    DataGodzina = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    Cena = table.Column<decimal>(type: "TEXT", nullable: false),
                    Oplacone = table.Column<bool>(type: "INTEGER", nullable: false),
                    KlientId = table.Column<int>(type: "INTEGER", nullable: true),
                    StrefaDostawId = table.Column<int>(type: "INTEGER", nullable: true),
                    PojazdId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paczki", x => x.IdPaczki);
                    table.ForeignKey(
                        name: "FK_Paczki_Osoby_KlientId",
                        column: x => x.KlientId,
                        principalTable: "Osoby",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Paczki_Pojazdy_PojazdId",
                        column: x => x.PojazdId,
                        principalTable: "Pojazdy",
                        principalColumn: "IdPojazdu");
                    table.ForeignKey(
                        name: "FK_Paczki_StrefyDostaw_StrefaDostawId",
                        column: x => x.StrefaDostawId,
                        principalTable: "StrefyDostaw",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Osoby",
                columns: new[] { "Id", "Discriminator", "ImieNazwisko", "NumerTelefonu", "Rola" },
                values: new object[,]
                {
                    { 1, "Uzytkownik", "Jan Kowalski", "+48500100200", 3 },
                    { 2, "Uzytkownik", "Marek Nowak", "+48500100300", 2 },
                    { 3, "Uzytkownik", "Anna Zielinska", "+48500100400", 1 }
                });

            migrationBuilder.InsertData(
                table: "StrefyDostaw",
                columns: new[] { "Id", "Granice", "NazwaStrefy", "StawkaZaKm" },
                values: new object[,]
                {
                    { 1, "Ul. Dekabrystow - Aleja NMP", "Centrum", 2.50m },
                    { 2, "Rakow - Rakow Dworzec", "Poludnie", 3.20m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Paczki_KlientId",
                table: "Paczki",
                column: "KlientId");

            migrationBuilder.CreateIndex(
                name: "IX_Paczki_PojazdId",
                table: "Paczki",
                column: "PojazdId");

            migrationBuilder.CreateIndex(
                name: "IX_Paczki_StrefaDostawId",
                table: "Paczki",
                column: "StrefaDostawId");

            migrationBuilder.CreateIndex(
                name: "IX_Pojazdy_PrzypisanyKurierId",
                table: "Pojazdy",
                column: "PrzypisanyKurierId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Paczki");

            migrationBuilder.DropTable(
                name: "Wiadomosci");

            migrationBuilder.DropTable(
                name: "Pojazdy");

            migrationBuilder.DropTable(
                name: "StrefyDostaw");

            migrationBuilder.DropTable(
                name: "Osoby");
        }
    }
}
