using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addcodeinRHDVRA : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "HazardCode",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActivityCode",
                table: "RiskActivities",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DVCode",
                table: "AnalyticsTwelves",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HazardCode",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "ActivityCode",
                table: "RiskActivities");

            migrationBuilder.DropColumn(
                name: "DVCode",
                table: "AnalyticsTwelves");
        }
    }
}
