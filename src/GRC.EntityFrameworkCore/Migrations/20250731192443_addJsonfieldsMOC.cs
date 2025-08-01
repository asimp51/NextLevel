using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addJsonfieldsMOC : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CostItemsJson",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImpactItemsJson",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TrainingItemsJson",
                table: "ManagementOfChanges",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CostItemsJson",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "ImpactItemsJson",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "TrainingItemsJson",
                table: "ManagementOfChanges");
        }
    }
}
