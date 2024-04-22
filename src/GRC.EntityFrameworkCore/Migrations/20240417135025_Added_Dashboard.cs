using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_Dashboard : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Dashboards",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationTime = table.Column<DateTime>(nullable: false),
                    CreatorUserId = table.Column<long>(nullable: true),
                    LastModificationTime = table.Column<DateTime>(nullable: true),
                    LastModifierUserId = table.Column<long>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeleterUserId = table.Column<long>(nullable: true),
                    DeletionTime = table.Column<DateTime>(nullable: true),
                    TenantId = table.Column<int>(nullable: true),
                    Name = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dashboards", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InternalAuditPlans_InternalAuditScheduleId",
                table: "InternalAuditPlans",
                column: "InternalAuditScheduleId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InternalAuditPlanChecklists_InternalAuditPlanId",
                table: "InternalAuditPlanChecklists",
                column: "InternalAuditPlanId",
                unique: true,
                filter: "[InternalAuditPlanId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Dashboards_TenantId",
                table: "Dashboards",
                column: "TenantId");

            migrationBuilder.AddForeignKey(
                name: "FK_InternalAuditPlanChecklists_InternalAuditPlans_InternalAuditPlanId",
                table: "InternalAuditPlanChecklists",
                column: "InternalAuditPlanId",
                principalTable: "InternalAuditPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InternalAuditPlans_InternalAuditSchedules_InternalAuditScheduleId",
                table: "InternalAuditPlans",
                column: "InternalAuditScheduleId",
                principalTable: "InternalAuditSchedules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InternalAuditPlanChecklists_InternalAuditPlans_InternalAuditPlanId",
                table: "InternalAuditPlanChecklists");

            migrationBuilder.DropForeignKey(
                name: "FK_InternalAuditPlans_InternalAuditSchedules_InternalAuditScheduleId",
                table: "InternalAuditPlans");

            migrationBuilder.DropTable(
                name: "Dashboards");

            migrationBuilder.DropIndex(
                name: "IX_InternalAuditPlans_InternalAuditScheduleId",
                table: "InternalAuditPlans");

            migrationBuilder.DropIndex(
                name: "IX_InternalAuditPlanChecklists_InternalAuditPlanId",
                table: "InternalAuditPlanChecklists");
        }
    }
}
