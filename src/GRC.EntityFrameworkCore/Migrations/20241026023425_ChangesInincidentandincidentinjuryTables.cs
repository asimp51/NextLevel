using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class ChangesInincidentandincidentinjuryTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "OrganizationUnitId",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IncidentDescription",
                table: "IncidentResponces",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PriorIncidentDescription",
                table: "IncidentResponces",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "IncidentInjuries",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EmploymentCategory",
                table: "IncidentInjuries",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LengthOfEmployment",
                table: "IncidentInjuries",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAddressOfHospital",
                table: "IncidentInjuries",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAddressOfPhysician",
                table: "IncidentInjuries",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OccupationTime",
                table: "IncidentInjuries",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_OrganizationUnitId",
                table: "Incidents",
                column: "OrganizationUnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_AbpOrganizationUnits_OrganizationUnitId",
                table: "Incidents",
                column: "OrganizationUnitId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_AbpOrganizationUnits_OrganizationUnitId",
                table: "Incidents");

            migrationBuilder.DropIndex(
                name: "IX_Incidents_OrganizationUnitId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "OrganizationUnitId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "IncidentDescription",
                table: "IncidentResponces");

            migrationBuilder.DropColumn(
                name: "PriorIncidentDescription",
                table: "IncidentResponces");

            migrationBuilder.DropColumn(
                name: "Department",
                table: "IncidentInjuries");

            migrationBuilder.DropColumn(
                name: "EmploymentCategory",
                table: "IncidentInjuries");

            migrationBuilder.DropColumn(
                name: "LengthOfEmployment",
                table: "IncidentInjuries");

            migrationBuilder.DropColumn(
                name: "NameAddressOfHospital",
                table: "IncidentInjuries");

            migrationBuilder.DropColumn(
                name: "NameAddressOfPhysician",
                table: "IncidentInjuries");

            migrationBuilder.DropColumn(
                name: "OccupationTime",
                table: "IncidentInjuries");
        }
    }
}
