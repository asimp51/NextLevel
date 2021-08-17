using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_RiskHazard9181 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsRiskAcceptable",
                table: "RiskHazards");

            migrationBuilder.AddColumn<int>(
                name: "IsBaseRiskAcceptable",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IsResidualRiskAcceptable",
                table: "RiskHazards",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsBaseRiskAcceptable",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "IsResidualRiskAcceptable",
                table: "RiskHazards");

            migrationBuilder.AddColumn<int>(
                name: "IsRiskAcceptable",
                table: "RiskHazards",
                type: "int",
                nullable: true);
        }
    }
}
