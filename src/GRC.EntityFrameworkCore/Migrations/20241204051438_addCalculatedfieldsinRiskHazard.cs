using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addCalculatedfieldsinRiskHazard : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "BaseRiskConsequenceMaxCalculated",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BaseRiskConsequenceMaxPercentage",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BaseRiskConsequenceMinCalculated",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BaseRiskConsequenceMinPercentage",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BaseRiskELV",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BaseRiskLikelihoodCalculated",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BaseRiskLikelihoodPercentage",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CurrentRiskConsequenceMaxCalculated",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CurrentRiskConsequenceMaxPercentage",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CurrentRiskConsequenceMinCalculated",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CurrentRiskConsequenceMinPercentage",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CurrentRiskELV",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CurrentRiskLikelihoodCalculated",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CurrentRiskLikelihoodPercentage",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ResidualRiskConsequenceMaxCalculated",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ResidualRiskConsequenceMaxPercentage",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ResidualRiskConsequenceMinCalculated",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ResidualRiskConsequenceMinPercentage",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ResidualRiskELV",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ResidualRiskLikelihoodCalculated",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ResidualRiskLikelihoodPercentage",
                table: "RiskHazards",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BaseRiskConsequenceMaxCalculated",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "BaseRiskConsequenceMaxPercentage",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "BaseRiskConsequenceMinCalculated",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "BaseRiskConsequenceMinPercentage",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "BaseRiskELV",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "BaseRiskLikelihoodCalculated",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "BaseRiskLikelihoodPercentage",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "CurrentRiskConsequenceMaxCalculated",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "CurrentRiskConsequenceMaxPercentage",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "CurrentRiskConsequenceMinCalculated",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "CurrentRiskConsequenceMinPercentage",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "CurrentRiskELV",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "CurrentRiskLikelihoodCalculated",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "CurrentRiskLikelihoodPercentage",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "ResidualRiskConsequenceMaxCalculated",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "ResidualRiskConsequenceMaxPercentage",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "ResidualRiskConsequenceMinCalculated",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "ResidualRiskConsequenceMinPercentage",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "ResidualRiskELV",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "ResidualRiskLikelihoodCalculated",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "ResidualRiskLikelihoodPercentage",
                table: "RiskHazards");
        }
    }
}
