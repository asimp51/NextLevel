using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddJsonDataToChecklistDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProcessIds",
                table: "ChecklistQuestions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JsonData",
                table: "ChecklistDetails",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProcessIds",
                table: "ChecklistQuestions");

            migrationBuilder.DropColumn(
                name: "JsonData",
                table: "ChecklistDetails");
        }
    }
}
