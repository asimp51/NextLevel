using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addstatcifieldInAllSetup : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "TypeOfChanges",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "RiskCategories",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "ProjectTypes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "PossibleCauses",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "ObjectiveLevels",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "NCSources",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "MediaTypes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "LTMonitoringFrequencies",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "LTMeetingTypes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "LTDesignations",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "InjuryNatures",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "InjuryClassifications",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "IncidentUnsafePeoples",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "IncidentUnsafeConditions",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "IncidentTreatments",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "IncidentSubCategories",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "IncidentPreventions",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "IncidentEstimators",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "IncidentClassifications",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "IncidentCategories",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "EnvironmentConditions",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "DocumentTypes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "DocumentCategories",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "DisposalMethods",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "TypeOfChanges");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "RiskCategories");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "ProjectTypes");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "PossibleCauses");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "ObjectiveLevels");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "NCSources");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "MediaTypes");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "LTMonitoringFrequencies");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "LTMeetingTypes");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "LTDesignations");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "InjuryNatures");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "InjuryClassifications");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "IncidentUnsafePeoples");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "IncidentUnsafeConditions");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "IncidentTreatments");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "IncidentSubCategories");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "IncidentPreventions");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "IncidentEstimators");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "IncidentClassifications");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "IncidentCategories");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "EnvironmentConditions");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "DocumentTypes");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "DocumentCategories");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "DisposalMethods");
        }
    }
}
