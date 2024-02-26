using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class removeFullAuditedfromIUAdepartmens : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_InternalAuditPlanChecklists_InternalAuditPlans_InternalAuditPlanId",
            //    table: "InternalAuditPlanChecklists");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_InternalAuditPlans_InternalAuditSchedules_InternalAuditScheduleId",
            //    table: "InternalAuditPlans");

            //migrationBuilder.DropIndex(
            //    name: "IX_InternalAuditPlans_InternalAuditScheduleId",
            //    table: "InternalAuditPlans");

            //migrationBuilder.DropIndex(
            //    name: "IX_InternalAuditPlanChecklists_InternalAuditPlanId",
            //    table: "InternalAuditPlanChecklists");

            migrationBuilder.DropIndex(
                name: "IX_InternalAuditActivityDepartments_TenantId",
                table: "InternalAuditActivityDepartments");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "InternalAuditActivityDepartments");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "InternalAuditActivityDepartments",
                type: "int",
                nullable: true);

            //migrationBuilder.CreateIndex(
            //    name: "IX_InternalAuditPlans_InternalAuditScheduleId",
            //    table: "InternalAuditPlans",
            //    column: "InternalAuditScheduleId",
            //    unique: true);

            //migrationBuilder.CreateIndex(
            //    name: "IX_InternalAuditPlanChecklists_InternalAuditPlanId",
            //    table: "InternalAuditPlanChecklists",
            //    column: "InternalAuditPlanId",
            //    unique: true,
            //    filter: "[InternalAuditPlanId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_InternalAuditActivityDepartments_TenantId",
                table: "InternalAuditActivityDepartments",
                column: "TenantId");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_InternalAuditPlanChecklists_InternalAuditPlans_InternalAuditPlanId",
            //    table: "InternalAuditPlanChecklists",
            //    column: "InternalAuditPlanId",
            //    principalTable: "InternalAuditPlans",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Restrict);

            //migrationBuilder.AddForeignKey(
            //    name: "FK_InternalAuditPlans_InternalAuditSchedules_InternalAuditScheduleId",
            //    table: "InternalAuditPlans",
            //    column: "InternalAuditScheduleId",
            //    principalTable: "InternalAuditSchedules",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Cascade);
        }
    }
}
