using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_ChecklistMaster8526 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChecklistTitle",
                table: "ChecklistMasters");

            migrationBuilder.AddColumn<int>(
                name: "ManagementSystemTypeId",
                table: "ChecklistMasters",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ManagementSystemTypeId",
                table: "ChecklistMasters");

            migrationBuilder.AddColumn<string>(
                name: "ChecklistTitle",
                table: "ChecklistMasters",
                type: "longtext CHARACTER SET utf8mb4",
                nullable: true);
        }
    }
}
