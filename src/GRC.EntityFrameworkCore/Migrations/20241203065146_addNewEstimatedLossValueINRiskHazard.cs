using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addNewEstimatedLossValueINRiskHazard : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CELVFormulaValue",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ELVData",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "IELVFormulaValue",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RELVFormulaValue",
                table: "RiskHazards",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CELVFormulaValue",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "ELVData",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "IELVFormulaValue",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "RELVFormulaValue",
                table: "RiskHazards");
        }
    }
}
