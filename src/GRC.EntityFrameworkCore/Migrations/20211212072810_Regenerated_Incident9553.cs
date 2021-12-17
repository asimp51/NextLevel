using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_Incident9553 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "shift",
                table: "Incidents",
                newName: "Shift");

            migrationBuilder.AddColumn<string>(
                name: "DetailInformation",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IncidentAnalysisId",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IncidentTreatmentId",
                table: "Incidents",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_IncidentAnalysisId",
                table: "Incidents",
                column: "IncidentAnalysisId");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_IncidentTreatmentId",
                table: "Incidents",
                column: "IncidentTreatmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_IncidentAnalysises_IncidentAnalysisId",
                table: "Incidents",
                column: "IncidentAnalysisId",
                principalTable: "IncidentAnalysises",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_IncidentTreatments_IncidentTreatmentId",
                table: "Incidents",
                column: "IncidentTreatmentId",
                principalTable: "IncidentTreatments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_IncidentAnalysises_IncidentAnalysisId",
                table: "Incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_IncidentTreatments_IncidentTreatmentId",
                table: "Incidents");

            migrationBuilder.DropIndex(
                name: "IX_Incidents_IncidentAnalysisId",
                table: "Incidents");

            migrationBuilder.DropIndex(
                name: "IX_Incidents_IncidentTreatmentId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "DetailInformation",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "IncidentAnalysisId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "IncidentTreatmentId",
                table: "Incidents");

            migrationBuilder.RenameColumn(
                name: "Shift",
                table: "Incidents",
                newName: "shift");
        }
    }
}
