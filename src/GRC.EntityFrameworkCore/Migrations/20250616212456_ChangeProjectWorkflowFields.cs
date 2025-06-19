using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class ChangeProjectWorkflowFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EasyRating",
                table: "ProjectFileWorkflows");

            migrationBuilder.DropColumn(
                name: "OrganizedRating",
                table: "ProjectFileWorkflows");

            migrationBuilder.DropColumn(
                name: "RelevantRating",
                table: "ProjectFileWorkflows");

            migrationBuilder.AddColumn<int>(
                name: "Practicality",
                table: "ProjectFileWorkflows",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Purpose",
                table: "ProjectFileWorkflows",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Usability",
                table: "ProjectFileWorkflows",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Practicality",
                table: "ProjectFileWorkflows");

            migrationBuilder.DropColumn(
                name: "Purpose",
                table: "ProjectFileWorkflows");

            migrationBuilder.DropColumn(
                name: "Usability",
                table: "ProjectFileWorkflows");

            migrationBuilder.AddColumn<int>(
                name: "EasyRating",
                table: "ProjectFileWorkflows",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OrganizedRating",
                table: "ProjectFileWorkflows",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RelevantRating",
                table: "ProjectFileWorkflows",
                type: "int",
                nullable: true);
        }
    }
}
