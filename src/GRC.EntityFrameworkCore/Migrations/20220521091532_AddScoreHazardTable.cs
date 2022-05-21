using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddScoreHazardTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LKId",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MatrixScore",
                table: "RiskHazards",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LKId",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "MatrixScore",
                table: "RiskHazards");
        }
    }
}
