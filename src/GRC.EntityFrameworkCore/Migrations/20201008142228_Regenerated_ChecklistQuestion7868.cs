using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_ChecklistQuestion7868 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChecklistMasterId",
                table: "ChecklistQuestions");

            migrationBuilder.DropColumn(
                name: "SubClauseNo",
                table: "ChecklistQuestions");

            migrationBuilder.AddColumn<int>(
                name: "ChecklistSubClauseId",
                table: "ChecklistQuestions",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Question",
                table: "ChecklistQuestions",
                maxLength: 500,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChecklistSubClauseId",
                table: "ChecklistQuestions");

            migrationBuilder.DropColumn(
                name: "Question",
                table: "ChecklistQuestions");

            migrationBuilder.AddColumn<int>(
                name: "ChecklistMasterId",
                table: "ChecklistQuestions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "SubClauseNo",
                table: "ChecklistQuestions",
                type: "varchar(100) CHARACTER SET utf8mb4",
                maxLength: 100,
                nullable: true);
        }
    }
}
