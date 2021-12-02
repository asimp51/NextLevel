using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addfilerelatedfields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileSize",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "ManagementReviews",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "StatusName",
                table: "ManagementReviews",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileSize",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                table: "InternalAuditSchedules",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "InternalAuditSchedules",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "InternalAuditSchedules",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileSize",
                table: "InternalAuditSchedules",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                table: "ImprovementProjects",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "ImprovementProjects",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileSize",
                table: "ImprovementProjects",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                table: "FollowUps",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "FollowUps",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileSize",
                table: "FollowUps",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                table: "DocumentManagements",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "DocumentManagements",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileSize",
                table: "DocumentManagements",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                table: "CorrectiveActionFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "CorrectiveActionFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileSize",
                table: "CorrectiveActionFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                table: "AuditFindings",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "AuditFindings",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileSize",
                table: "AuditFindings",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                table: "AgendaTasks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "AgendaTasks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileSize",
                table: "AgendaTasks",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileExtension",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "StatusName",
                table: "ManagementReviews");

            migrationBuilder.DropColumn(
                name: "FileExtension",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "FileExtension",
                table: "InternalAuditSchedules");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "InternalAuditSchedules");

            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "InternalAuditSchedules");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "InternalAuditSchedules");

            migrationBuilder.DropColumn(
                name: "FileExtension",
                table: "ImprovementProjects");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "ImprovementProjects");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "ImprovementProjects");

            migrationBuilder.DropColumn(
                name: "FileExtension",
                table: "FollowUps");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "FollowUps");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "FollowUps");

            migrationBuilder.DropColumn(
                name: "FileExtension",
                table: "DocumentManagements");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "DocumentManagements");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "DocumentManagements");

            migrationBuilder.DropColumn(
                name: "FileExtension",
                table: "CorrectiveActionFiles");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "CorrectiveActionFiles");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "CorrectiveActionFiles");

            migrationBuilder.DropColumn(
                name: "FileExtension",
                table: "AuditFindings");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "AuditFindings");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "AuditFindings");

            migrationBuilder.DropColumn(
                name: "FileExtension",
                table: "AgendaTasks");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "AgendaTasks");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "AgendaTasks");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "ManagementReviews",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);
        }
    }
}
