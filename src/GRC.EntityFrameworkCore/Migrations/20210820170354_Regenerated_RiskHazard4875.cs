using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_RiskHazard4875 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RiskActivityId",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RiskHazards_RiskActivityId",
                table: "RiskHazards",
                column: "RiskActivityId");

            migrationBuilder.AddForeignKey(
                name: "FK_RiskHazards_RiskActivities_RiskActivityId",
                table: "RiskHazards",
                column: "RiskActivityId",
                principalTable: "RiskActivities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RiskHazards_RiskActivities_RiskActivityId",
                table: "RiskHazards");

            migrationBuilder.DropIndex(
                name: "IX_RiskHazards_RiskActivityId",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "RiskActivityId",
                table: "RiskHazards");
        }
    }
}
