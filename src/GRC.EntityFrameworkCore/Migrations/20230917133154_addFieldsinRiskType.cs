using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addFieldsinRiskType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LowMediumAppetiteDescription",
                table: "RiskTypes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LowMediumAppetiteExample",
                table: "RiskTypes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LowMediumAppetiteTitle",
                table: "RiskTypes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModerateHighAppetiteDescription",
                table: "RiskTypes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModerateHighAppetiteExample",
                table: "RiskTypes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModerateHighAppetiteTitle",
                table: "RiskTypes",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LowMediumAppetiteDescription",
                table: "RiskTypes");

            migrationBuilder.DropColumn(
                name: "LowMediumAppetiteExample",
                table: "RiskTypes");

            migrationBuilder.DropColumn(
                name: "LowMediumAppetiteTitle",
                table: "RiskTypes");

            migrationBuilder.DropColumn(
                name: "ModerateHighAppetiteDescription",
                table: "RiskTypes");

            migrationBuilder.DropColumn(
                name: "ModerateHighAppetiteExample",
                table: "RiskTypes");

            migrationBuilder.DropColumn(
                name: "ModerateHighAppetiteTitle",
                table: "RiskTypes");
        }
    }
}
