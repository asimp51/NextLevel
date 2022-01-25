using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_Incident2665 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Activities",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "AssaultDepartmentId",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "AssaultUserId",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Classification",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EquipAvailable",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EquipSpecified",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EquipUsed",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Equipment",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IncidentAnyWitness",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IncidentNotified",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IncidentNotifiedName",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IncidentWitnessName",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IsSafe",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ObservationInvolved",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ObservationLocation",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ObservationNotification",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ObservationShift",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ObservationSituation",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ObservationWintnessName",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ObservationWitness",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PoliceCalled",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PoliceDescription",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PossibleAction",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PossibleCause",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Site",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WeatherCondition",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WhatHappend",
                table: "Incidents",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_AssaultDepartmentId",
                table: "Incidents",
                column: "AssaultDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_AssaultUserId",
                table: "Incidents",
                column: "AssaultUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_AbpOrganizationUnits_AssaultDepartmentId",
                table: "Incidents",
                column: "AssaultDepartmentId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_AbpUsers_AssaultUserId",
                table: "Incidents",
                column: "AssaultUserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_AbpOrganizationUnits_AssaultDepartmentId",
                table: "Incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_AbpUsers_AssaultUserId",
                table: "Incidents");

            migrationBuilder.DropIndex(
                name: "IX_Incidents_AssaultDepartmentId",
                table: "Incidents");

            migrationBuilder.DropIndex(
                name: "IX_Incidents_AssaultUserId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "Activities",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "AssaultDepartmentId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "AssaultUserId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "Classification",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "EquipAvailable",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "EquipSpecified",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "EquipUsed",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "Equipment",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "IncidentAnyWitness",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "IncidentNotified",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "IncidentNotifiedName",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "IncidentWitnessName",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "IsSafe",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "ObservationInvolved",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "ObservationLocation",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "ObservationNotification",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "ObservationShift",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "ObservationSituation",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "ObservationWintnessName",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "ObservationWitness",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "PoliceCalled",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "PoliceDescription",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "PossibleAction",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "PossibleCause",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "Site",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "WeatherCondition",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "WhatHappend",
                table: "Incidents");
        }
    }
}
