using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addOUinRiskType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "OrganizationUnitId",
                table: "RiskTypes",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RiskTypes_OrganizationUnitId",
                table: "RiskTypes",
                column: "OrganizationUnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_RiskTypes_AbpOrganizationUnits_OrganizationUnitId",
                table: "RiskTypes",
                column: "OrganizationUnitId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RiskTypes_AbpOrganizationUnits_OrganizationUnitId",
                table: "RiskTypes");

            migrationBuilder.DropIndex(
                name: "IX_RiskTypes_OrganizationUnitId",
                table: "RiskTypes");

            migrationBuilder.DropColumn(
                name: "OrganizationUnitId",
                table: "RiskTypes");
        }
    }
}
