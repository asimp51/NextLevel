using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_Incident1502 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "EmployeeId",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeName",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "IncidentDate",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IncidentSubCategoryId",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsEmployee",
                table: "Incidents",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Latitude",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Longitude",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameReportedby",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ReportedById",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shift",
                table: "Incidents",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_EmployeeId",
                table: "Incidents",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_IncidentSubCategoryId",
                table: "Incidents",
                column: "IncidentSubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_ReportedById",
                table: "Incidents",
                column: "ReportedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_AbpUsers_EmployeeId",
                table: "Incidents",
                column: "EmployeeId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_IncidentSubCategories_IncidentSubCategoryId",
                table: "Incidents",
                column: "IncidentSubCategoryId",
                principalTable: "IncidentSubCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_AbpUsers_ReportedById",
                table: "Incidents",
                column: "ReportedById",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_AbpUsers_EmployeeId",
                table: "Incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_IncidentSubCategories_IncidentSubCategoryId",
                table: "Incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_AbpUsers_ReportedById",
                table: "Incidents");

            migrationBuilder.DropIndex(
                name: "IX_Incidents_EmployeeId",
                table: "Incidents");

            migrationBuilder.DropIndex(
                name: "IX_Incidents_IncidentSubCategoryId",
                table: "Incidents");

            migrationBuilder.DropIndex(
                name: "IX_Incidents_ReportedById",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "EmployeeName",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "IncidentDate",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "IncidentSubCategoryId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "IsEmployee",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "NameReportedby",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "ReportedById",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "shift",
                table: "Incidents");
        }
    }
}
