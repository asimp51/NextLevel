using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addResponseTableIntoIncident : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "AssignedToId",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DirectCause",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExternalOrganization",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FileSize",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IncidentCalculatorId",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IncidentCondition",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IncidentCostId",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IncidentCrisisTeamId",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IncidentResponseTeamId",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IncidentRisk",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InvestigationRequired",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "LWD",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NotifiedDate",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PriorIncident",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PriorIncidentDescription",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RCA",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RCADescription",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Reportable",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResponseDescription",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TargetDate",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WhoNoified",
                table: "Incidents",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_AssignedToId",
                table: "Incidents",
                column: "AssignedToId");

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_AbpUsers_AssignedToId",
                table: "Incidents",
                column: "AssignedToId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_AbpUsers_AssignedToId",
                table: "Incidents");

            migrationBuilder.DropIndex(
                name: "IX_Incidents_AssignedToId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "AssignedToId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "DirectCause",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "ExternalOrganization",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "FileExtension",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "IncidentCalculatorId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "IncidentCondition",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "IncidentCostId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "IncidentCrisisTeamId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "IncidentResponseTeamId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "IncidentRisk",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "InvestigationRequired",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "LWD",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "NotifiedDate",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "PriorIncident",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "PriorIncidentDescription",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "RCA",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "RCADescription",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "Reportable",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "ResponseDescription",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "TargetDate",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "WhoNoified",
                table: "Incidents");
        }
    }
}
