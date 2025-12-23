using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YeniSporSalonu.Migrations
{
    /// <inheritdoc />
    public partial class YeniTarihler2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "KayitTarihi",
                table: "Uyeler",
                newName: "BitisTarihi");

            migrationBuilder.AddColumn<DateTime>(
                name: "BaslangicTarihi",
                table: "Uyeler",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "Admin",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sifre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admin", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Admin");

            migrationBuilder.DropColumn(
                name: "BaslangicTarihi",
                table: "Uyeler");

            migrationBuilder.RenameColumn(
                name: "BitisTarihi",
                table: "Uyeler",
                newName: "KayitTarihi");
        }
    }
}
