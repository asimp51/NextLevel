using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_Weekday2853 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MasterRecordId",
                table: "Weekdays",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ModuleId",
                table: "Weekdays",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModuleName",
                table: "Weekdays",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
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
    }
}
