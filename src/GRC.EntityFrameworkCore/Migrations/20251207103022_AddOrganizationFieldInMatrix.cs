using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddOrganizationFieldInMatrix : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "OrganizationUnitId",
                table: "RiskMatrixes",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RiskMatrixes_OrganizationUnitId",
                table: "RiskMatrixes",
                column: "OrganizationUnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_RiskMatrixes_AbpOrganizationUnits_OrganizationUnitId",
                table: "RiskMatrixes",
                column: "OrganizationUnitId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RiskMatrixes_AbpOrganizationUnits_OrganizationUnitId",
                table: "RiskMatrixes");

            migrationBuilder.DropIndex(
                name: "IX_RiskMatrixes_OrganizationUnitId",
                table: "RiskMatrixes");

            migrationBuilder.DropColumn(
                name: "OrganizationUnitId",
                table: "RiskMatrixes");
        }
    }
}
