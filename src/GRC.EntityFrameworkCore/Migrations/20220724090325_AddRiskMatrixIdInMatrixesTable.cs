using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddRiskMatrixIdInMatrixesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RiskMatrixId",
                table: "Likelihoods",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RiskMatrixId",
                table: "LegendKeys",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RiskMatrixId",
                table: "Consequences",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RiskMatrixId",
                table: "Likelihoods");

            migrationBuilder.DropColumn(
                name: "RiskMatrixId",
                table: "LegendKeys");

            migrationBuilder.DropColumn(
                name: "RiskMatrixId",
                table: "Consequences");
        }
    }
}
