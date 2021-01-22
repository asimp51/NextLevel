using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_ContextIssue7308 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NegativeIssue",
                table: "ContextIssues");

            migrationBuilder.DropColumn(
                name: "PossitiveIssue",
                table: "ContextIssues");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NegativeIssue",
                table: "ContextIssues",
                type: "longtext CHARACTER SET utf8mb4",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PossitiveIssue",
                table: "ContextIssues",
                type: "longtext CHARACTER SET utf8mb4",
                nullable: true);
        }
    }
}
