using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addFilePathtoAllRequirdTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "TrainingRegisters",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FileSize",
                table: "TrainingRegisters",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "Todolists",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MFilePath",
                table: "SkillSetResults",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MFileSize",
                table: "SkillSetResults",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SFilePath",
                table: "SkillSetResults",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SFileSize",
                table: "SkillSetResults",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "ProjectFileWorkflows",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "InternalAuditPlans",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "AuditFindings",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "ApplicationCommentses",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "Todolists");

            migrationBuilder.DropColumn(
                name: "MFilePath",
                table: "SkillSetResults");

            migrationBuilder.DropColumn(
                name: "MFileSize",
                table: "SkillSetResults");

            migrationBuilder.DropColumn(
                name: "SFilePath",
                table: "SkillSetResults");

            migrationBuilder.DropColumn(
                name: "SFileSize",
                table: "SkillSetResults");

            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "ProjectFileWorkflows");

            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "InternalAuditPlans");

            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "AuditFindings");

            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "ApplicationCommentses");
        }
    }
}
