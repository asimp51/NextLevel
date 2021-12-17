using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_IncidentCategory9423 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Favorite",
                table: "IncidentCategories",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Fonticon",
                table: "IncidentCategories",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IsShow",
                table: "IncidentCategories",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "LinkedImage",
                table: "IncidentCategories",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Favorite",
                table: "IncidentCategories");

            migrationBuilder.DropColumn(
                name: "Fonticon",
                table: "IncidentCategories");

            migrationBuilder.DropColumn(
                name: "IsShow",
                table: "IncidentCategories");

            migrationBuilder.DropColumn(
                name: "LinkedImage",
                table: "IncidentCategories");
        }
    }
}
