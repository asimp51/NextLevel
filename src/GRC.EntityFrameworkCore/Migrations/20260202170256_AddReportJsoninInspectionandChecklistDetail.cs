using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddReportJsoninInspectionandChecklistDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ReportSettings",
                table: "Inspections",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReportSettings",
                table: "ChecklistDetails",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReportSettings",
                table: "Inspections");

            migrationBuilder.DropColumn(
                name: "ReportSettings",
                table: "ChecklistDetails");
        }
    }
}
