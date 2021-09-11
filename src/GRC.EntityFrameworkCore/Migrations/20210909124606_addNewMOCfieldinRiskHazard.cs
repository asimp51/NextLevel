using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addNewMOCfieldinRiskHazard : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ManagementOfChangeId",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RiskHazards_ManagementOfChangeId",
                table: "RiskHazards",
                column: "ManagementOfChangeId");

            migrationBuilder.AddForeignKey(
                name: "FK_RiskHazards_ManagementOfChanges_ManagementOfChangeId",
                table: "RiskHazards",
                column: "ManagementOfChangeId",
                principalTable: "ManagementOfChanges",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RiskHazards_ManagementOfChanges_ManagementOfChangeId",
                table: "RiskHazards");

            migrationBuilder.DropIndex(
                name: "IX_RiskHazards_ManagementOfChangeId",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "ManagementOfChangeId",
                table: "RiskHazards");
        }
    }
}
