using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_AgendaTask1664 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "AgendaTasks",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ModuleId",
                table: "AgendaTasks",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Progress",
                table: "AgendaTasks",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TaskPriority",
                table: "AgendaTasks",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TaskStatus",
                table: "AgendaTasks",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "TaskTitle",
                table: "AgendaTasks",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "AgendaTasks");

            migrationBuilder.DropColumn(
                name: "ModuleId",
                table: "AgendaTasks");

            migrationBuilder.DropColumn(
                name: "Progress",
                table: "AgendaTasks");

            migrationBuilder.DropColumn(
                name: "TaskPriority",
                table: "AgendaTasks");

            migrationBuilder.DropColumn(
                name: "TaskStatus",
                table: "AgendaTasks");

            migrationBuilder.DropColumn(
                name: "TaskTitle",
                table: "AgendaTasks");
        }
    }
}
