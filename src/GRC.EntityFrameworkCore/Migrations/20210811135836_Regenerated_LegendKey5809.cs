using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_LegendKey5809 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Color",
                table: "LegendKeys",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "LegendKeys",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Max",
                table: "LegendKeys",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Min",
                table: "LegendKeys",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Color",
                table: "LegendKeys");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "LegendKeys");

            migrationBuilder.DropColumn(
                name: "Max",
                table: "LegendKeys");

            migrationBuilder.DropColumn(
                name: "Min",
                table: "LegendKeys");
        }
    }
}
