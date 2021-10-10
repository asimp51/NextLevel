using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_AuditFinding8842 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AuditFindings_InternalAuditSchedules_InternalAuditScheduleId",
                table: "AuditFindings");

            migrationBuilder.DropIndex(
                name: "IX_AuditFindings_InternalAuditScheduleId",
                table: "AuditFindings");

            migrationBuilder.DropColumn(
                name: "InternalAuditScheduleId",
                table: "AuditFindings");

            migrationBuilder.AddColumn<int>(
                name: "InternalAuditPlanId",
                table: "AuditFindings",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InternalAuditPlanId",
                table: "AuditFindings");

            migrationBuilder.AddColumn<int>(
                name: "InternalAuditScheduleId",
                table: "AuditFindings",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AuditFindings_InternalAuditScheduleId",
                table: "AuditFindings",
                column: "InternalAuditScheduleId");

            migrationBuilder.AddForeignKey(
                name: "FK_AuditFindings_InternalAuditSchedules_InternalAuditScheduleId",
                table: "AuditFindings",
                column: "InternalAuditScheduleId",
                principalTable: "InternalAuditSchedules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
