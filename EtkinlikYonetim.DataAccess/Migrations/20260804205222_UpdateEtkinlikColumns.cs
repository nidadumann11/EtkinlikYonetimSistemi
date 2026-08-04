using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EtkinlikYonetim.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateEtkinlikColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UzunAciklama",
                table: "Etkinlikler",
                newName: "OlusturulmaTarihi");

            migrationBuilder.AlterColumn<string>(
                name: "KisaAciklama",
                table: "Etkinlikler",
                type: "TEXT",
                maxLength: 512,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 512);

            migrationBuilder.AddColumn<string>(
                name: "Aciklama",
                table: "Etkinlikler",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Aciklama",
                table: "Etkinlikler");

            migrationBuilder.RenameColumn(
                name: "OlusturulmaTarihi",
                table: "Etkinlikler",
                newName: "UzunAciklama");

            migrationBuilder.AlterColumn<string>(
                name: "KisaAciklama",
                table: "Etkinlikler",
                type: "TEXT",
                maxLength: 512,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 512,
                oldNullable: true);
        }
    }
}
