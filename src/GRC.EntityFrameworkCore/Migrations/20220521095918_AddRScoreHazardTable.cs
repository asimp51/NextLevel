using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddRScoreHazardTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MatrixScore",
                table: "RiskHazards");

            migrationBuilder.AddColumn<int>(
                name: "BaseMatrixScore",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ResidualMatrixScore",
                table: "RiskHazards",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BaseMatrixScore",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "ResidualMatrixScore",
                table: "RiskHazards");

            migrationBuilder.AddColumn<int>(
                name: "MatrixScore",
                table: "RiskHazards",
                type: "int",
                nullable: true);
        }
    }
}
