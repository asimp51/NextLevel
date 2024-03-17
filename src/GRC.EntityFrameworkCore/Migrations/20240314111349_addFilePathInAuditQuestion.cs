using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addFilePathInAuditQuestion : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "AuditQuestions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                table: "AuditQuestions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "AuditQuestions",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FileSize",
                table: "AuditQuestions",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "AuditQuestions");

            migrationBuilder.DropColumn(
                name: "FileExtension",
                table: "AuditQuestions");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "AuditQuestions");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "AuditQuestions");
        }
    }
}
