using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addOUinInterestedparties : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "OrganizationUnitId",
                table: "InterestedParties",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_InterestedParties_OrganizationUnitId",
                table: "InterestedParties",
                column: "OrganizationUnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_InterestedParties_AbpOrganizationUnits_OrganizationUnitId",
                table: "InterestedParties",
                column: "OrganizationUnitId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InterestedParties_AbpOrganizationUnits_OrganizationUnitId",
                table: "InterestedParties");

            migrationBuilder.DropIndex(
                name: "IX_InterestedParties_OrganizationUnitId",
                table: "InterestedParties");

            migrationBuilder.DropColumn(
                name: "OrganizationUnitId",
                table: "InterestedParties");
        }
    }
}
