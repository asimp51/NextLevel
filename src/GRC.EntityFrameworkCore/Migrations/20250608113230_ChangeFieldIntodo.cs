using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class ChangeFieldIntodo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WeightageProgress",
                table: "Todolists");

            migrationBuilder.DropColumn(
                name: "WeightageProgress",
                table: "Objectives");

            migrationBuilder.AddColumn<decimal>(
                name: "WeightagePercentage",
                table: "Todolists",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "WeightagePercentage",
                table: "Objectives",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WeightagePercentage",
                table: "Todolists");

            migrationBuilder.DropColumn(
                name: "WeightagePercentage",
                table: "Objectives");

            migrationBuilder.AddColumn<decimal>(
                name: "WeightageProgress",
                table: "Todolists",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "WeightageProgress",
                table: "Objectives",
                type: "decimal(18,2)",
                nullable: true);
        }
    }
}
