using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_Incident4769 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IncidentPreventionId",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IncidentUnsafeConditionId",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IncidentUnsafePeopleId",
                table: "Incidents",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_IncidentPreventionId",
                table: "Incidents",
                column: "IncidentPreventionId");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_IncidentUnsafeConditionId",
                table: "Incidents",
                column: "IncidentUnsafeConditionId");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_IncidentUnsafePeopleId",
                table: "Incidents",
                column: "IncidentUnsafePeopleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_IncidentPreventions_IncidentPreventionId",
                table: "Incidents",
                column: "IncidentPreventionId",
                principalTable: "IncidentPreventions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_IncidentUnsafeConditions_IncidentUnsafeConditionId",
                table: "Incidents",
                column: "IncidentUnsafeConditionId",
                principalTable: "IncidentUnsafeConditions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_IncidentUnsafePeoples_IncidentUnsafePeopleId",
                table: "Incidents",
                column: "IncidentUnsafePeopleId",
                principalTable: "IncidentUnsafePeoples",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_IncidentPreventions_IncidentPreventionId",
                table: "Incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_IncidentUnsafeConditions_IncidentUnsafeConditionId",
                table: "Incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_IncidentUnsafePeoples_IncidentUnsafePeopleId",
                table: "Incidents");

            migrationBuilder.DropIndex(
                name: "IX_Incidents_IncidentPreventionId",
                table: "Incidents");

            migrationBuilder.DropIndex(
                name: "IX_Incidents_IncidentUnsafeConditionId",
                table: "Incidents");

            migrationBuilder.DropIndex(
                name: "IX_Incidents_IncidentUnsafePeopleId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "IncidentPreventionId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "IncidentUnsafeConditionId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "IncidentUnsafePeopleId",
                table: "Incidents");
        }
    }
}
