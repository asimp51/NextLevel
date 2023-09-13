using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addAppetiteTypeExampleInRiskType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AppetiteDescription",
                table: "RiskTypes");

            migrationBuilder.DropColumn(
                name: "AppetiteExample",
                table: "RiskTypes");

            migrationBuilder.DropColumn(
                name: "AppetiteTitle",
                table: "RiskTypes");

            migrationBuilder.AddColumn<string>(
                name: "HighAppetiteDescription",
                table: "RiskTypes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HighAppetiteExample",
                table: "RiskTypes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HighAppetiteTitle",
                table: "RiskTypes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LowAppetiteDescription",
                table: "RiskTypes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LowAppetiteExample",
                table: "RiskTypes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LowAppetiteTitle",
                table: "RiskTypes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModerateAppetiteDescription",
                table: "RiskTypes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModerateAppetiteExample",
                table: "RiskTypes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModerateAppetiteTitle",
                table: "RiskTypes",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HighAppetiteDescription",
                table: "RiskTypes");

            migrationBuilder.DropColumn(
                name: "HighAppetiteExample",
                table: "RiskTypes");

            migrationBuilder.DropColumn(
                name: "HighAppetiteTitle",
                table: "RiskTypes");

            migrationBuilder.DropColumn(
                name: "LowAppetiteDescription",
                table: "RiskTypes");

            migrationBuilder.DropColumn(
                name: "LowAppetiteExample",
                table: "RiskTypes");

            migrationBuilder.DropColumn(
                name: "LowAppetiteTitle",
                table: "RiskTypes");

            migrationBuilder.DropColumn(
                name: "ModerateAppetiteDescription",
                table: "RiskTypes");

            migrationBuilder.DropColumn(
                name: "ModerateAppetiteExample",
                table: "RiskTypes");

            migrationBuilder.DropColumn(
                name: "ModerateAppetiteTitle",
                table: "RiskTypes");

            migrationBuilder.AddColumn<string>(
                name: "AppetiteDescription",
                table: "RiskTypes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AppetiteExample",
                table: "RiskTypes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AppetiteTitle",
                table: "RiskTypes",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
