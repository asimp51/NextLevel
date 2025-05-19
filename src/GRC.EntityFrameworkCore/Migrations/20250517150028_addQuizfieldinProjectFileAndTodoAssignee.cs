using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addQuizfieldinProjectFileAndTodoAssignee : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "QuizHistory",
                table: "TodoAssignees",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Quiz",
                table: "ProjectFiles",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QuizHistory",
                table: "TodoAssignees");

            migrationBuilder.DropColumn(
                name: "Quiz",
                table: "ProjectFiles");
        }
    }
}
