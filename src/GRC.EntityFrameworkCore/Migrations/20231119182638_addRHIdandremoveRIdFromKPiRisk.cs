using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addRHIdandremoveRIdFromKPiRisk : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KPIRisks_Risks_RiskId",
                table: "KPIRisks");

            migrationBuilder.AddForeignKey(
                name: "FK_KPIRisks_RiskHazards_RiskId",
                table: "KPIRisks",
                column: "RiskId",
                principalTable: "RiskHazards",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KPIRisks_RiskHazards_RiskId",
                table: "KPIRisks");

            migrationBuilder.AddForeignKey(
                name: "FK_KPIRisks_Risks_RiskId",
                table: "KPIRisks",
                column: "RiskId",
                principalTable: "Risks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
