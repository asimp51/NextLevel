using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_HSECategory6200 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Fonticon",
                table: "HSECategories",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsShow",
                table: "HSECategories",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Fonticon",
                table: "HSECategories");

            migrationBuilder.DropColumn(
                name: "IsShow",
                table: "HSECategories");
        }
    }
}
