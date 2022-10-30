using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_Weekday3295 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DayId",
                table: "Weekdays");

            migrationBuilder.DropColumn(
                name: "MasterRecordId",
                table: "Weekdays");

            migrationBuilder.DropColumn(
                name: "ModuleId",
                table: "Weekdays");

            migrationBuilder.DropColumn(
                name: "ModuleName",
                table: "Weekdays");

            migrationBuilder.AddColumn<int>(
                name: "ProjectId",
                table: "Weekdays",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Weekdays_ProjectId",
                table: "Weekdays",
                column: "ProjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_Weekdays_Projects_ProjectId",
                table: "Weekdays",
                column: "ProjectId",
                principalTable: "Projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Weekdays_Projects_ProjectId",
                table: "Weekdays");

            migrationBuilder.DropIndex(
                name: "IX_Weekdays_ProjectId",
                table: "Weekdays");

            migrationBuilder.DropColumn(
                name: "ProjectId",
                table: "Weekdays");

            migrationBuilder.AddColumn<int>(
                name: "DayId",
                table: "Weekdays",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MasterRecordId",
                table: "Weekdays",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ModuleId",
                table: "Weekdays",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModuleName",
                table: "Weekdays",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
