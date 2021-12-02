using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_HSESite5553 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                table: "HSESites",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "HSESites",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "HSESites",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FileSize",
                table: "HSESites",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileExtension",
                table: "HSESites");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "HSESites");

            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "HSESites");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "HSESites");
        }
    }
}
