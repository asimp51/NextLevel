using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addRiskTypeExample : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MRMCode",
                table: "ManagementReviews");

            //migrationBuilder.AddColumn<string>(
            //    name: "AutoCode",
            //    table: "Todolists",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "AutoCode",
            //    table: "Risks",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "AutoCode",
            //    table: "RiskHazards",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "AutoCode",
            //    table: "RiskActivities",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "AutoCode",
            //    table: "Projects",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "AutoCode",
            //    table: "Objectives",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "AutoCode",
            //    table: "ManagementReviews",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "AutoCode",
            //    table: "ManagementOfChanges",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "AutoCode",
            //    table: "KPIs",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "AutoCode",
            //    table: "InternalAuditSchedules",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "AutoCode",
            //    table: "Incidents",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "AutoCode",
            //    table: "ImprovementProjects",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "AutoCode",
            //    table: "FormBuilders",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "AutoCode",
            //    table: "DocumentManagements",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "AutoCode",
            //    table: "CorrectiveActions",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "AutoCode",
            //    table: "ChecklistDetails",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "AutoCode",
            //    table: "Calibrations",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "AutoCode",
            //    table: "AbpUsers",
            //    nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
            //    name: "AutoCode",
            //    table: "Todolists");

            //migrationBuilder.DropColumn(
            //    name: "AutoCode",
            //    table: "Risks");

            //migrationBuilder.DropColumn(
            //    name: "AutoCode",
            //    table: "RiskHazards");

            //migrationBuilder.DropColumn(
            //    name: "AutoCode",
            //    table: "RiskActivities");

            //migrationBuilder.DropColumn(
            //    name: "AutoCode",
            //    table: "Projects");

            //migrationBuilder.DropColumn(
            //    name: "AutoCode",
            //    table: "Objectives");

            //migrationBuilder.DropColumn(
            //    name: "AutoCode",
            //    table: "ManagementReviews");

            //migrationBuilder.DropColumn(
            //    name: "AutoCode",
            //    table: "ManagementOfChanges");

            //migrationBuilder.DropColumn(
            //    name: "AutoCode",
            //    table: "KPIs");

            //migrationBuilder.DropColumn(
            //    name: "AutoCode",
            //    table: "InternalAuditSchedules");

            //migrationBuilder.DropColumn(
            //    name: "AutoCode",
            //    table: "Incidents");

            //migrationBuilder.DropColumn(
            //    name: "AutoCode",
            //    table: "ImprovementProjects");

            //migrationBuilder.DropColumn(
            //    name: "AutoCode",
            //    table: "FormBuilders");

            //migrationBuilder.DropColumn(
            //    name: "AutoCode",
            //    table: "DocumentManagements");

            //migrationBuilder.DropColumn(
            //    name: "AutoCode",
            //    table: "CorrectiveActions");

            //migrationBuilder.DropColumn(
            //    name: "AutoCode",
            //    table: "ChecklistDetails");

            //migrationBuilder.DropColumn(
            //    name: "AutoCode",
            //    table: "Calibrations");

            //migrationBuilder.DropColumn(
            //    name: "AutoCode",
            //    table: "AbpUsers");

            migrationBuilder.AddColumn<string>(
                name: "MRMCode",
                table: "ManagementReviews",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
