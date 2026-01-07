using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addControlLimit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ControlImpact",
                table: "RiskMitigations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ControlImpact",
                table: "RiskControls",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ControlImpact",
                table: "RiskMitigations");

            migrationBuilder.DropColumn(
                name: "ControlImpact",
                table: "RiskControls");
        }
    }
}
