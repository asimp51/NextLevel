using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddMultipleDDlinMOC : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DocumentManagementIds",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrganizationUnitIds",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProcessIds",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VerifiedByIds",
                table: "ManagementOfChanges",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DocumentManagementIds",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "OrganizationUnitIds",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "ProcessIds",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "VerifiedByIds",
                table: "ManagementOfChanges");
        }
    }
}
