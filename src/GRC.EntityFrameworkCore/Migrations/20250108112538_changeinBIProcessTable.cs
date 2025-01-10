using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class changeinBIProcessTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BusinessImpactId",
                table: "BIProcesses",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "OrganizationUnitId",
                table: "BIProcesses",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BIProcesses_BusinessImpactId",
                table: "BIProcesses",
                column: "BusinessImpactId");

            migrationBuilder.CreateIndex(
                name: "IX_BIProcesses_OrganizationUnitId",
                table: "BIProcesses",
                column: "OrganizationUnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_BIProcesses_BusinessImpacts_BusinessImpactId",
                table: "BIProcesses",
                column: "BusinessImpactId",
                principalTable: "BusinessImpacts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BIProcesses_AbpOrganizationUnits_OrganizationUnitId",
                table: "BIProcesses",
                column: "OrganizationUnitId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BIProcesses_BusinessImpacts_BusinessImpactId",
                table: "BIProcesses");

            migrationBuilder.DropForeignKey(
                name: "FK_BIProcesses_AbpOrganizationUnits_OrganizationUnitId",
                table: "BIProcesses");

            migrationBuilder.DropIndex(
                name: "IX_BIProcesses_BusinessImpactId",
                table: "BIProcesses");

            migrationBuilder.DropIndex(
                name: "IX_BIProcesses_OrganizationUnitId",
                table: "BIProcesses");

            migrationBuilder.DropColumn(
                name: "BusinessImpactId",
                table: "BIProcesses");

            migrationBuilder.DropColumn(
                name: "OrganizationUnitId",
                table: "BIProcesses");
        }
    }
}
