using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addnewdrationfieldinincidentsubcost : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IncidentEstimatorId",
                table: "IncidentCostHeads",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Duration",
                table: "IncidendSubCosts",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Second",
                table: "IncidendSubCosts",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_IncidentCostHeads_IncidentEstimatorId",
                table: "IncidentCostHeads",
                column: "IncidentEstimatorId");

            migrationBuilder.AddForeignKey(
                name: "FK_IncidentCostHeads_IncidentEstimators_IncidentEstimatorId",
                table: "IncidentCostHeads",
                column: "IncidentEstimatorId",
                principalTable: "IncidentEstimators",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IncidentCostHeads_IncidentEstimators_IncidentEstimatorId",
                table: "IncidentCostHeads");

            migrationBuilder.DropIndex(
                name: "IX_IncidentCostHeads_IncidentEstimatorId",
                table: "IncidentCostHeads");

            migrationBuilder.DropColumn(
                name: "IncidentEstimatorId",
                table: "IncidentCostHeads");

            migrationBuilder.DropColumn(
                name: "Duration",
                table: "IncidendSubCosts");

            migrationBuilder.DropColumn(
                name: "Second",
                table: "IncidendSubCosts");
        }
    }
}
