using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_RiskIdentification7386 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ManagementOfChangeId",
                table: "RiskIdentifications",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RiskIdentifications_ManagementOfChangeId",
                table: "RiskIdentifications",
                column: "ManagementOfChangeId");

            migrationBuilder.AddForeignKey(
                name: "FK_RiskIdentifications_ManagementOfChanges_ManagementOfChangeId",
                table: "RiskIdentifications",
                column: "ManagementOfChangeId",
                principalTable: "ManagementOfChanges",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RiskIdentifications_ManagementOfChanges_ManagementOfChangeId",
                table: "RiskIdentifications");

            migrationBuilder.DropIndex(
                name: "IX_RiskIdentifications_ManagementOfChangeId",
                table: "RiskIdentifications");

            migrationBuilder.DropColumn(
                name: "ManagementOfChangeId",
                table: "RiskIdentifications");
        }
    }
}
