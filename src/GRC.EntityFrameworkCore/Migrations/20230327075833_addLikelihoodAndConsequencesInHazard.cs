using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addLikelihoodAndConsequencesInHazard : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BaseMatrixConsequences",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BaseMatrixLikelihood",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResidualMatrixConsequences",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResidualMatrixLikelihood",
                table: "RiskHazards",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BaseMatrixConsequences",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "BaseMatrixLikelihood",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "ResidualMatrixConsequences",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "ResidualMatrixLikelihood",
                table: "RiskHazards");
        }
    }
}
