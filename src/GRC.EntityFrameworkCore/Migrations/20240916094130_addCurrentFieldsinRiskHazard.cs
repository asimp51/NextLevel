using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addCurrentFieldsinRiskHazard : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CurrentMatrixConsequences",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentMatrixLikelihood",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CurrentMatrixScore",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CurrentRiskMatrixToolId",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentRiskRatingColor",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentRiskRatingName",
                table: "RiskHazards",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentMatrixConsequences",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "CurrentMatrixLikelihood",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "CurrentMatrixScore",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "CurrentRiskMatrixToolId",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "CurrentRiskRatingColor",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "CurrentRiskRatingName",
                table: "RiskHazards");
        }
    }
}
