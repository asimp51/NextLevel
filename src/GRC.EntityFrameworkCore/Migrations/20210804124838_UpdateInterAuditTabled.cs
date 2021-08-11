using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class UpdateInterAuditTabled : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AuditSummery",
                table: "InternalAuditSchedules",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CancelReason",
                table: "InternalAuditSchedules",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsCancel",
                table: "InternalAuditSchedules",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Progress",
                table: "InternalAuditPlans",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsFinished",
                table: "InternalAuditActivities",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Progress",
                table: "InternalAuditActivities",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AuditSummery",
                table: "InternalAuditSchedules");

            migrationBuilder.DropColumn(
                name: "CancelReason",
                table: "InternalAuditSchedules");

            migrationBuilder.DropColumn(
                name: "IsCancel",
                table: "InternalAuditSchedules");

            migrationBuilder.DropColumn(
                name: "Progress",
                table: "InternalAuditPlans");

            migrationBuilder.DropColumn(
                name: "IsFinished",
                table: "InternalAuditActivities");

            migrationBuilder.DropColumn(
                name: "Progress",
                table: "InternalAuditActivities");
        }
    }
}
