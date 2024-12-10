using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addRiskFactorCalculationinRiskHazard : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "BaseRiskReductionFactor",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CurrentRiskReductionFactor",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ResidualRiskReductionFactor",
                table: "RiskHazards",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BaseRiskReductionFactor",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "CurrentRiskReductionFactor",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "ResidualRiskReductionFactor",
                table: "RiskHazards");
        }
    }
}
