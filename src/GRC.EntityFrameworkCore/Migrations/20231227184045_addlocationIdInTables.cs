using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addlocationIdInTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "Weekdays",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "TypeOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "Todolists",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "tblTeams",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "Risks",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "RiskCategories",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "RequiredResouses",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "RecordGroupTypes",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "Projects",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "OrganizationalCharts",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "ObjectiveLevels",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "MediaTypes",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "ManagementReviews",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "LTDesignations",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "LTAuditTypes",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "LTAuditCriterias",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SectorId",
                table: "Locations",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "KPIs",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "KPICategories",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "InternalAuditSchedules",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "FormBuilders",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "DocumentTypes",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "DocumentManagements",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "DocumentCategories",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "DisposalMethods",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "ChecklistMasters",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "Calibrations",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "AbpUsers",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "AbpRoles",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "Weekdays");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "TypeOfChanges");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "Todolists");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "tblTeams");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "Risks");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "RiskCategories");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "RequiredResouses");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "RecordGroupTypes");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "OrganizationalCharts");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "ObjectiveLevels");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "MediaTypes");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "ManagementReviews");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "LTDesignations");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "LTAuditTypes");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "LTAuditCriterias");

            migrationBuilder.DropColumn(
                name: "SectorId",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "KPIs");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "KPICategories");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "InternalAuditSchedules");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "FormBuilders");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "DocumentTypes");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "DocumentManagements");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "DocumentCategories");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "DisposalMethods");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "ChecklistMasters");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "Calibrations");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "AbpUsers");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "AbpRoles");
        }
    }
}
