using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addDepartmentinProjects : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "OrganizationUnitId",
                table: "Projects",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Projects_OrganizationUnitId",
                table: "Projects",
                column: "OrganizationUnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_AbpOrganizationUnits_OrganizationUnitId",
                table: "Projects",
                column: "OrganizationUnitId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Projects_AbpOrganizationUnits_OrganizationUnitId",
                table: "Projects");

            migrationBuilder.DropIndex(
                name: "IX_Projects_OrganizationUnitId",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "OrganizationUnitId",
                table: "Projects");
        }
    }
}
