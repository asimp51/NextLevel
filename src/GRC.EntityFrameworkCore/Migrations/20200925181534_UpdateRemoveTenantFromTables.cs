using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class UpdateRemoveTenantFromTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InternalAuditScheduleDepartmentses_TenantId",
                table: "InternalAuditScheduleDepartmentses");

            migrationBuilder.DropIndex(
                name: "IX_InternalAuditScheduleAuditCriteriases_TenantId",
                table: "InternalAuditScheduleAuditCriteriases");

            migrationBuilder.DropIndex(
                name: "IX_InternalAuditPlans_TenantId",
                table: "InternalAuditPlans");

            migrationBuilder.DropIndex(
                name: "IX_InternalAuditPlanAuditTeams_TenantId",
                table: "InternalAuditPlanAuditTeams");

            migrationBuilder.DropIndex(
                name: "IX_InternalAuditPlanAuditors_TenantId",
                table: "InternalAuditPlanAuditors");

            migrationBuilder.DropIndex(
                name: "IX_InternalAuditActivityAuditTeams_TenantId",
                table: "InternalAuditActivityAuditTeams");

            migrationBuilder.DropIndex(
                name: "IX_InternalAuditActivityAuditors_TenantId",
                table: "InternalAuditActivityAuditors");

            migrationBuilder.DropIndex(
                name: "IX_InternalAuditActivities_TenantId",
                table: "InternalAuditActivities");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "InternalAuditScheduleDepartmentses");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "InternalAuditScheduleAuditCriteriases");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "InternalAuditPlans");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "InternalAuditPlanAuditTeams");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "InternalAuditPlanAuditors");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "InternalAuditActivityAuditTeams");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "InternalAuditActivityAuditors");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "InternalAuditActivities");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "InternalAuditScheduleDepartmentses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "InternalAuditScheduleAuditCriteriases",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "InternalAuditPlans",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "InternalAuditPlanAuditTeams",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "InternalAuditPlanAuditors",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "InternalAuditActivityAuditTeams",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "InternalAuditActivityAuditors",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "InternalAuditActivities",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_InternalAuditScheduleDepartmentses_TenantId",
                table: "InternalAuditScheduleDepartmentses",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_InternalAuditScheduleAuditCriteriases_TenantId",
                table: "InternalAuditScheduleAuditCriteriases",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_InternalAuditPlans_TenantId",
                table: "InternalAuditPlans",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_InternalAuditPlanAuditTeams_TenantId",
                table: "InternalAuditPlanAuditTeams",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_InternalAuditPlanAuditors_TenantId",
                table: "InternalAuditPlanAuditors",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_InternalAuditActivityAuditTeams_TenantId",
                table: "InternalAuditActivityAuditTeams",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_InternalAuditActivityAuditors_TenantId",
                table: "InternalAuditActivityAuditors",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_InternalAuditActivities_TenantId",
                table: "InternalAuditActivities",
                column: "TenantId");
        }
    }
}
