using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addAnalysesInOU : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PESTELAnalyses",
                table: "AbpOrganizationUnits",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SWOTAnalyses",
                table: "AbpOrganizationUnits",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PESTELAnalyses",
                table: "AbpOrganizationUnits");

            migrationBuilder.DropColumn(
                name: "SWOTAnalyses",
                table: "AbpOrganizationUnits");
        }
    }
}
