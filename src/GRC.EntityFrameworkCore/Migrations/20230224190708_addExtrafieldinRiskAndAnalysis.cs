using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addExtrafieldinRiskAndAnalysis : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MasterRecordId",
                table: "Risks",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ModuleId",
                table: "Risks",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ModuleName",
                table: "Risks",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MasterRecordId",
                table: "AnalyticsTwelves",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ModuleId",
                table: "AnalyticsTwelves",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ModuleName",
                table: "AnalyticsTwelves",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MasterRecordId",
                table: "Risks");

            migrationBuilder.DropColumn(
                name: "ModuleId",
                table: "Risks");

            migrationBuilder.DropColumn(
                name: "ModuleName",
                table: "Risks");

            migrationBuilder.DropColumn(
                name: "MasterRecordId",
                table: "AnalyticsTwelves");

            migrationBuilder.DropColumn(
                name: "ModuleId",
                table: "AnalyticsTwelves");

            migrationBuilder.DropColumn(
                name: "ModuleName",
                table: "AnalyticsTwelves");
        }
    }
}
