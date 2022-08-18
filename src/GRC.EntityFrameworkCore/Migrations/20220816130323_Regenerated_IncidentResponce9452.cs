using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_IncidentResponce9452 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IncidentCalculatorId",
                table: "IncidentResponces",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IncidentId",
                table: "IncidentResponces",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_IncidentResponces_IncidentId",
                table: "IncidentResponces",
                column: "IncidentId");

            migrationBuilder.AddForeignKey(
                name: "FK_IncidentResponces_Incidents_IncidentId",
                table: "IncidentResponces",
                column: "IncidentId",
                principalTable: "Incidents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IncidentResponces_Incidents_IncidentId",
                table: "IncidentResponces");

            migrationBuilder.DropIndex(
                name: "IX_IncidentResponces_IncidentId",
                table: "IncidentResponces");

            migrationBuilder.DropColumn(
                name: "IncidentCalculatorId",
                table: "IncidentResponces");

            migrationBuilder.DropColumn(
                name: "IncidentId",
                table: "IncidentResponces");
        }
    }
}
