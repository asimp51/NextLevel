using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addAppetiteInRiskType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AppetiteDescription",
                table: "RiskTypes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AppetiteTitle",
                table: "RiskTypes",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AppetiteDescription",
                table: "RiskTypes");

            migrationBuilder.DropColumn(
                name: "AppetiteTitle",
                table: "RiskTypes");
        }
    }
}
