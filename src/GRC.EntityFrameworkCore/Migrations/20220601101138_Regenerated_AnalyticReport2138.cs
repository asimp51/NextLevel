using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_AnalyticReport2138 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "From",
                table: "AnalyticReports",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "OrganizationUnitId",
                table: "AnalyticReports",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StartPeriod",
                table: "AnalyticReports",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "To",
                table: "AnalyticReports",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UserId",
                table: "AnalyticReports",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticReports_OrganizationUnitId",
                table: "AnalyticReports",
                column: "OrganizationUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticReports_UserId",
                table: "AnalyticReports",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyticReports_AbpOrganizationUnits_OrganizationUnitId",
                table: "AnalyticReports",
                column: "OrganizationUnitId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyticReports_AbpUsers_UserId",
                table: "AnalyticReports",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnalyticReports_AbpOrganizationUnits_OrganizationUnitId",
                table: "AnalyticReports");

            migrationBuilder.DropForeignKey(
                name: "FK_AnalyticReports_AbpUsers_UserId",
                table: "AnalyticReports");

            migrationBuilder.DropIndex(
                name: "IX_AnalyticReports_OrganizationUnitId",
                table: "AnalyticReports");

            migrationBuilder.DropIndex(
                name: "IX_AnalyticReports_UserId",
                table: "AnalyticReports");

            migrationBuilder.DropColumn(
                name: "From",
                table: "AnalyticReports");

            migrationBuilder.DropColumn(
                name: "OrganizationUnitId",
                table: "AnalyticReports");

            migrationBuilder.DropColumn(
                name: "StartPeriod",
                table: "AnalyticReports");

            migrationBuilder.DropColumn(
                name: "To",
                table: "AnalyticReports");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "AnalyticReports");
        }
    }
}
