using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_Objective2319 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "MonitoringId",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "Responsibility",
                table: "Objectives");

            migrationBuilder.AlterColumn<int>(
                name: "ObjectiveLevelId",
                table: "Objectives",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "MonitoringFrequencyId",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "OrganizationUnitId",
                table: "Objectives",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "UserId",
                table: "Objectives",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_Objectives_MonitoringFrequencyId",
                table: "Objectives",
                column: "MonitoringFrequencyId");

            migrationBuilder.CreateIndex(
                name: "IX_Objectives_ObjectiveLevelId",
                table: "Objectives",
                column: "ObjectiveLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_Objectives_OrganizationUnitId",
                table: "Objectives",
                column: "OrganizationUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Objectives_ProcessId",
                table: "Objectives",
                column: "ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_Objectives_UserId",
                table: "Objectives",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Objectives_LTMonitoringFrequencies_MonitoringFrequencyId",
                table: "Objectives",
                column: "MonitoringFrequencyId",
                principalTable: "LTMonitoringFrequencies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Objectives_ObjectiveLevels_ObjectiveLevelId",
                table: "Objectives",
                column: "ObjectiveLevelId",
                principalTable: "ObjectiveLevels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Objectives_AbpOrganizationUnits_OrganizationUnitId",
                table: "Objectives",
                column: "OrganizationUnitId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Objectives_LTProcesses_ProcessId",
                table: "Objectives",
                column: "ProcessId",
                principalTable: "LTProcesses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Objectives_AbpUsers_UserId",
                table: "Objectives",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Objectives_LTMonitoringFrequencies_MonitoringFrequencyId",
                table: "Objectives");

            migrationBuilder.DropForeignKey(
                name: "FK_Objectives_ObjectiveLevels_ObjectiveLevelId",
                table: "Objectives");

            migrationBuilder.DropForeignKey(
                name: "FK_Objectives_AbpOrganizationUnits_OrganizationUnitId",
                table: "Objectives");

            migrationBuilder.DropForeignKey(
                name: "FK_Objectives_LTProcesses_ProcessId",
                table: "Objectives");

            migrationBuilder.DropForeignKey(
                name: "FK_Objectives_AbpUsers_UserId",
                table: "Objectives");

            migrationBuilder.DropIndex(
                name: "IX_Objectives_MonitoringFrequencyId",
                table: "Objectives");

            migrationBuilder.DropIndex(
                name: "IX_Objectives_ObjectiveLevelId",
                table: "Objectives");

            migrationBuilder.DropIndex(
                name: "IX_Objectives_OrganizationUnitId",
                table: "Objectives");

            migrationBuilder.DropIndex(
                name: "IX_Objectives_ProcessId",
                table: "Objectives");

            migrationBuilder.DropIndex(
                name: "IX_Objectives_UserId",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "MonitoringFrequencyId",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "OrganizationUnitId",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Objectives");

            migrationBuilder.AlterColumn<int>(
                name: "ObjectiveLevelId",
                table: "Objectives",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DepartmentId",
                table: "Objectives",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<int>(
                name: "MonitoringId",
                table: "Objectives",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Responsibility",
                table: "Objectives",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
