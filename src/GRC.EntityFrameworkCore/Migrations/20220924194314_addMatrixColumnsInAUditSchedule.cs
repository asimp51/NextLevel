using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addMatrixColumnsInAUditSchedule : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Control",
                table: "InternalAuditSchedules",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Improvement",
                table: "InternalAuditSchedules",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Metrics",
                table: "InternalAuditSchedules",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Procedure",
                table: "InternalAuditSchedules",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Control",
                table: "InternalAuditSchedules");

            migrationBuilder.DropColumn(
                name: "Improvement",
                table: "InternalAuditSchedules");

            migrationBuilder.DropColumn(
                name: "Metrics",
                table: "InternalAuditSchedules");

            migrationBuilder.DropColumn(
                name: "Procedure",
                table: "InternalAuditSchedules");
        }
    }
}
