using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EONIS.Api.Migrations
{
    /// <inheritdoc />
    public partial class ProsireniProizvodISlike : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Boja",
                table: "Proizvodi",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Brend",
                table: "Proizvodi",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OblikOkvira",
                table: "Proizvodi",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VrstaStakla",
                table: "Proizvodi",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SlikeProizvoda",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProizvodId = table.Column<int>(type: "int", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Redosled = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SlikeProizvoda", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SlikeProizvoda_Proizvodi_ProizvodId",
                        column: x => x.ProizvodId,
                        principalTable: "Proizvodi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Kategorije",
                columns: new[] { "Id", "Naziv", "Opis", "UrlSlike" },
                values: new object[] { 4, "Kontaktna sočiva", "Meka i tvrda kontaktna sočiva", null });

            migrationBuilder.CreateIndex(
                name: "IX_SlikeProizvoda_ProizvodId",
                table: "SlikeProizvoda",
                column: "ProizvodId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SlikeProizvoda");

            migrationBuilder.DeleteData(
                table: "Kategorije",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DropColumn(
                name: "Boja",
                table: "Proizvodi");

            migrationBuilder.DropColumn(
                name: "Brend",
                table: "Proizvodi");

            migrationBuilder.DropColumn(
                name: "OblikOkvira",
                table: "Proizvodi");

            migrationBuilder.DropColumn(
                name: "VrstaStakla",
                table: "Proizvodi");
        }
    }
}
