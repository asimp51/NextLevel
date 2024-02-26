using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_InternalAuditActivityDepartment8104 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "InternalAuditActivityDepartments");

            migrationBuilder.DropColumn(
                name: "CreatorUserId",
                table: "InternalAuditActivityDepartments");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "InternalAuditActivityDepartments");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "InternalAuditActivityDepartments");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "InternalAuditActivityDepartments");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "InternalAuditActivityDepartments");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "InternalAuditActivityDepartments");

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

        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "InternalAuditActivityDepartments",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "CreatorUserId",
                table: "InternalAuditActivityDepartments",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "InternalAuditActivityDepartments",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "InternalAuditActivityDepartments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "InternalAuditActivityDepartments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "InternalAuditActivityDepartments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "InternalAuditActivityDepartments",
                type: "bigint",
                nullable: true);
        }
    }
}
