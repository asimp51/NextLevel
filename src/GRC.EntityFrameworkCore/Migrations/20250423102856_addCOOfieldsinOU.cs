using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addCOOfieldsinOU : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "AbpOrganizationUnits",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanySize",
                table: "AbpOrganizationUnits",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                table: "AbpOrganizationUnits",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Locations",
                table: "AbpOrganizationUnits",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrganizationalChart",
                table: "AbpOrganizationUnits",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PESTEL",
                table: "AbpOrganizationUnits",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Products",
                table: "AbpOrganizationUnits",
                maxLength: 65536,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SWOT",
                table: "AbpOrganizationUnits",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Scope",
                table: "AbpOrganizationUnits",
                maxLength: 65536,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Sections",
                table: "AbpOrganizationUnits",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Sector",
                table: "AbpOrganizationUnits",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Sectors",
                table: "AbpOrganizationUnits",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Stakeholders",
                table: "AbpOrganizationUnits",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Standards",
                table: "AbpOrganizationUnits",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "AbpOrganizationUnits");

            migrationBuilder.DropColumn(
                name: "CompanySize",
                table: "AbpOrganizationUnits");

            migrationBuilder.DropColumn(
                name: "CountryId",
                table: "AbpOrganizationUnits");

            migrationBuilder.DropColumn(
                name: "Locations",
                table: "AbpOrganizationUnits");

            migrationBuilder.DropColumn(
                name: "OrganizationalChart",
                table: "AbpOrganizationUnits");

            migrationBuilder.DropColumn(
                name: "PESTEL",
                table: "AbpOrganizationUnits");

            migrationBuilder.DropColumn(
                name: "Products",
                table: "AbpOrganizationUnits");

            migrationBuilder.DropColumn(
                name: "SWOT",
                table: "AbpOrganizationUnits");

            migrationBuilder.DropColumn(
                name: "Scope",
                table: "AbpOrganizationUnits");

            migrationBuilder.DropColumn(
                name: "Sections",
                table: "AbpOrganizationUnits");

            migrationBuilder.DropColumn(
                name: "Sector",
                table: "AbpOrganizationUnits");

            migrationBuilder.DropColumn(
                name: "Sectors",
                table: "AbpOrganizationUnits");

            migrationBuilder.DropColumn(
                name: "Stakeholders",
                table: "AbpOrganizationUnits");

            migrationBuilder.DropColumn(
                name: "Standards",
                table: "AbpOrganizationUnits");
        }
    }
}
