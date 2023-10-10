using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addAutoCodeinAllTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RiskCode",
                table: "Risks");

            migrationBuilder.DropColumn(
                name: "HazardCode",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "ActivityCode",
                table: "RiskActivities");

            migrationBuilder.DropColumn(
                name: "ProjectCode",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "ObjectiveCode",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "MOCCode",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "KPICode",
                table: "KPIs");

            migrationBuilder.DropColumn(
                name: "AuditCode",
                table: "InternalAuditSchedules");

            migrationBuilder.DropColumn(
                name: "IncidentCode",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "ProjectCode",
                table: "ImprovementProjects");

            migrationBuilder.DropColumn(
                name: "FBCode",
                table: "FormBuilders");

            migrationBuilder.DropColumn(
                name: "CARCode",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "EmployeesNo",
                table: "AbpUsers");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RiskCode",
                table: "Risks",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HazardCode",
                table: "RiskHazards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActivityCode",
                table: "RiskActivities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProjectCode",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ObjectiveCode",
                table: "Objectives",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MOCCode",
                table: "ManagementOfChanges",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KPICode",
                table: "KPIs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AuditCode",
                table: "InternalAuditSchedules",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IncidentCode",
                table: "Incidents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProjectCode",
                table: "ImprovementProjects",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FBCode",
                table: "FormBuilders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CARCode",
                table: "CorrectiveActions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeesNo",
                table: "AbpUsers",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
