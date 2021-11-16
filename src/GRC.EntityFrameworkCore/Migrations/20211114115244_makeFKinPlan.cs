using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class makeFKinPlan : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "AuditPurpose",
                table: "InternalAuditSchedules",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_InternalAuditPlanAuditTeams_InternalAuditPlanId",
                table: "InternalAuditPlanAuditTeams",
                column: "InternalAuditPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_InternalAuditPlanAuditors_InternalAuditPlanId",
                table: "InternalAuditPlanAuditors",
                column: "InternalAuditPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_InternalAuditActivityAuditTeams_InternalAuditActivityId",
                table: "InternalAuditActivityAuditTeams",
                column: "InternalAuditActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_InternalAuditActivityAuditors_InternalAuditActivityId",
                table: "InternalAuditActivityAuditors",
                column: "InternalAuditActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_InternalAuditActivities_InternalAuditPlanId",
                table: "InternalAuditActivities",
                column: "InternalAuditPlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_InternalAuditActivities_InternalAuditPlans_InternalAuditPlanId",
                table: "InternalAuditActivities",
                column: "InternalAuditPlanId",
                principalTable: "InternalAuditPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InternalAuditActivityAuditors_InternalAuditActivities_InternalAuditActivityId",
                table: "InternalAuditActivityAuditors",
                column: "InternalAuditActivityId",
                principalTable: "InternalAuditActivities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InternalAuditActivityAuditTeams_InternalAuditActivities_InternalAuditActivityId",
                table: "InternalAuditActivityAuditTeams",
                column: "InternalAuditActivityId",
                principalTable: "InternalAuditActivities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InternalAuditPlanAuditors_InternalAuditPlans_InternalAuditPlanId",
                table: "InternalAuditPlanAuditors",
                column: "InternalAuditPlanId",
                principalTable: "InternalAuditPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InternalAuditPlanAuditTeams_InternalAuditPlans_InternalAuditPlanId",
                table: "InternalAuditPlanAuditTeams",
                column: "InternalAuditPlanId",
                principalTable: "InternalAuditPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InternalAuditActivities_InternalAuditPlans_InternalAuditPlanId",
                table: "InternalAuditActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_InternalAuditActivityAuditors_InternalAuditActivities_InternalAuditActivityId",
                table: "InternalAuditActivityAuditors");

            migrationBuilder.DropForeignKey(
                name: "FK_InternalAuditActivityAuditTeams_InternalAuditActivities_InternalAuditActivityId",
                table: "InternalAuditActivityAuditTeams");

            migrationBuilder.DropForeignKey(
                name: "FK_InternalAuditPlanAuditors_InternalAuditPlans_InternalAuditPlanId",
                table: "InternalAuditPlanAuditors");

            migrationBuilder.DropForeignKey(
                name: "FK_InternalAuditPlanAuditTeams_InternalAuditPlans_InternalAuditPlanId",
                table: "InternalAuditPlanAuditTeams");

            migrationBuilder.DropIndex(
                name: "IX_InternalAuditPlanAuditTeams_InternalAuditPlanId",
                table: "InternalAuditPlanAuditTeams");

            migrationBuilder.DropIndex(
                name: "IX_InternalAuditPlanAuditors_InternalAuditPlanId",
                table: "InternalAuditPlanAuditors");

            migrationBuilder.DropIndex(
                name: "IX_InternalAuditActivityAuditTeams_InternalAuditActivityId",
                table: "InternalAuditActivityAuditTeams");

            migrationBuilder.DropIndex(
                name: "IX_InternalAuditActivityAuditors_InternalAuditActivityId",
                table: "InternalAuditActivityAuditors");

            migrationBuilder.DropIndex(
                name: "IX_InternalAuditActivities_InternalAuditPlanId",
                table: "InternalAuditActivities");

            migrationBuilder.AlterColumn<string>(
                name: "AuditPurpose",
                table: "InternalAuditSchedules",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 500,
                oldNullable: true);
        }
    }
}
