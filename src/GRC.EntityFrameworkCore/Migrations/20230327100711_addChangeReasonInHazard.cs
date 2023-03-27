using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addChangeReasonInHazard : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BaseRiskChangeReasonId",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ResidualRiskChangeReasonId",
                table: "RiskHazards",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BaseRiskChangeReasonId",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "ResidualRiskChangeReasonId",
                table: "RiskHazards");
        }
    }
}
