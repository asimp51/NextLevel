using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_Objective9263 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Objectives_LTMonitoringFrequencies_MonitoringFrequencyId",
                table: "Objectives");

            migrationBuilder.DropForeignKey(
                name: "FK_Objectives_LTProcesses_ProcessId",
                table: "Objectives");

            migrationBuilder.DropIndex(
                name: "IX_Objectives_MonitoringFrequencyId",
                table: "Objectives");

            migrationBuilder.DropIndex(
                name: "IX_Objectives_ProcessId",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "MonitoringFrequencyId",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "ProcessId",
                table: "Objectives");

            migrationBuilder.AlterColumn<int>(
                name: "ObjectivePeriod",
                table: "Objectives",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext CHARACTER SET utf8mb4",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FromDate",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsQuarterly",
                table: "Objectives",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsTeam",
                table: "Objectives",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Progress",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ToDate",
                table: "Objectives",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FromDate",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "IsQuarterly",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "IsTeam",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "Progress",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "ToDate",
                table: "Objectives");

            migrationBuilder.AlterColumn<string>(
                name: "ObjectivePeriod",
                table: "Objectives",
                type: "longtext CHARACTER SET utf8mb4",
                nullable: true,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MonitoringFrequencyId",
                table: "Objectives",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProcessId",
                table: "Objectives",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Objectives_MonitoringFrequencyId",
                table: "Objectives",
                column: "MonitoringFrequencyId");

            migrationBuilder.CreateIndex(
                name: "IX_Objectives_ProcessId",
                table: "Objectives",
                column: "ProcessId");

            migrationBuilder.AddForeignKey(
                name: "FK_Objectives_LTMonitoringFrequencies_MonitoringFrequencyId",
                table: "Objectives",
                column: "MonitoringFrequencyId",
                principalTable: "LTMonitoringFrequencies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Objectives_LTProcesses_ProcessId",
                table: "Objectives",
                column: "ProcessId",
                principalTable: "LTProcesses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
