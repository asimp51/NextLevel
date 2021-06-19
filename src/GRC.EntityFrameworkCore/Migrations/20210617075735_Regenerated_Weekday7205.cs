using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_Weekday7205 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MasterRecordId",
                table: "Weekdays");

            migrationBuilder.DropColumn(
                name: "ModuleId",
                table: "Weekdays");

            migrationBuilder.DropColumn(
                name: "ModuleName",
                table: "Weekdays");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MasterRecordId",
                table: "Weekdays",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ModuleId",
                table: "Weekdays",
                type: "longtext CHARACTER SET utf8mb4",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModuleName",
                table: "Weekdays",
                type: "longtext CHARACTER SET utf8mb4",
                nullable: true);
        }
    }
}
