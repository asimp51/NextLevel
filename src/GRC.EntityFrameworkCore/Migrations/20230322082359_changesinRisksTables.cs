using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class changesinRisksTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "MasterRecordId",
                table: "Risks",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "ControlLimit",
                table: "RiskMitigations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReasonForChange",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ModuleId",
                table: "AnalyticsTwelves",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "MasterRecordId",
                table: "AnalyticsTwelves",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ControlLimit",
                table: "RiskMitigations");

            migrationBuilder.DropColumn(
                name: "ReasonForChange",
                table: "RiskHazards");

            migrationBuilder.AlterColumn<int>(
                name: "MasterRecordId",
                table: "Risks",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ModuleId",
                table: "AnalyticsTwelves",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "MasterRecordId",
                table: "AnalyticsTwelves",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);
        }
    }
}
