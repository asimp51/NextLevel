using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addratinginProjectfilesWorkflow : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EasyRating",
                table: "ProjectFileWorkflows",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OrganizedRating",
                table: "ProjectFileWorkflows",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RelevantRating",
                table: "ProjectFileWorkflows",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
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
        }
    }
}
