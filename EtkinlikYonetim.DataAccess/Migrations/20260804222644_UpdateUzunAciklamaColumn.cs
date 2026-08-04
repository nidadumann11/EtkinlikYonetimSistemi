using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EtkinlikYonetim.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateUzunAciklamaColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Aciklama",
                table: "Etkinlikler",
                newName: "UzunAciklama");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UzunAciklama",
                table: "Etkinlikler",
                newName: "Aciklama");
        }
    }
}
