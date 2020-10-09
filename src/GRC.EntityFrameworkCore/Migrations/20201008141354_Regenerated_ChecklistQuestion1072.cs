using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_ChecklistQuestion1072 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClauseNo",
                table: "ChecklistQuestions");

            migrationBuilder.DropColumn(
                name: "Question",
                table: "ChecklistQuestions");

            migrationBuilder.AddColumn<string>(
                name: "SubClauseNo",
                table: "ChecklistQuestions",
                maxLength: 100,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SubClauseNo",
                table: "ChecklistQuestions");

            migrationBuilder.AddColumn<string>(
                name: "ClauseNo",
                table: "ChecklistQuestions",
                type: "varchar(100) CHARACTER SET utf8mb4",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Question",
                table: "ChecklistQuestions",
                type: "varchar(500) CHARACTER SET utf8mb4",
                maxLength: 500,
                nullable: true);
        }
    }
}
