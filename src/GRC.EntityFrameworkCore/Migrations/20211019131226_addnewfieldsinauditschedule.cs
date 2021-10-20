using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addnewfieldsinauditschedule : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AuditSummery",
                table: "InternalAuditSchedules");

            migrationBuilder.AddColumn<string>(
                name: "AuditSummary",
                table: "InternalAuditSchedules",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Confidentiality",
                table: "InternalAuditSchedules",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Objective",
                table: "InternalAuditSchedules",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Observation",
                table: "InternalAuditSchedules",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AuditSummary",
                table: "InternalAuditSchedules");

            migrationBuilder.DropColumn(
                name: "Confidentiality",
                table: "InternalAuditSchedules");

            migrationBuilder.DropColumn(
                name: "Objective",
                table: "InternalAuditSchedules");

            migrationBuilder.DropColumn(
                name: "Observation",
                table: "InternalAuditSchedules");

            migrationBuilder.AddColumn<string>(
                name: "AuditSummery",
                table: "InternalAuditSchedules",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
