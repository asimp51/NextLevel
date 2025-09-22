using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addDynamicJson : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DynamicJson",
                table: "BusinessImpacts",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DynamicJson",
                table: "BIGenerals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DynamicJson",
                table: "BCPlans",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DynamicJson",
                table: "BCExercises",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DynamicJson",
                table: "BusinessImpacts");

            migrationBuilder.DropColumn(
                name: "DynamicJson",
                table: "BIGenerals");

            migrationBuilder.DropColumn(
                name: "DynamicJson",
                table: "BCPlans");

            migrationBuilder.DropColumn(
                name: "DynamicJson",
                table: "BCExercises");
        }
    }
}
