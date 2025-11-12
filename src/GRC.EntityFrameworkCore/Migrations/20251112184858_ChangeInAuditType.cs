using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class ChangeInAuditType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AutidTypeTranslates_LTAuditTypes_AuditTypeId",
                table: "AutidTypeTranslates");

            migrationBuilder.DropIndex(
                name: "IX_AutidTypeTranslates_AuditTypeId",
                table: "AutidTypeTranslates");

            migrationBuilder.DropColumn(
                name: "AuditTypeName",
                table: "LTAuditTypes");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "LTAuditTypes");

            migrationBuilder.DropColumn(
                name: "AuditTypeId",
                table: "AutidTypeTranslates");

            migrationBuilder.DropColumn(
                name: "LanguageCode",
                table: "AutidTypeTranslates");

            migrationBuilder.AddColumn<string>(
                name: "DefaultAuditTypeName",
                table: "LTAuditTypes",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CoreId",
                table: "AutidTypeTranslates",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Language",
                table: "AutidTypeTranslates",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AutidTypeTranslates_CoreId",
                table: "AutidTypeTranslates",
                column: "CoreId");

            migrationBuilder.AddForeignKey(
                name: "FK_AutidTypeTranslates_LTAuditTypes_CoreId",
                table: "AutidTypeTranslates",
                column: "CoreId",
                principalTable: "LTAuditTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AutidTypeTranslates_LTAuditTypes_CoreId",
                table: "AutidTypeTranslates");

            migrationBuilder.DropIndex(
                name: "IX_AutidTypeTranslates_CoreId",
                table: "AutidTypeTranslates");

            migrationBuilder.DropColumn(
                name: "DefaultAuditTypeName",
                table: "LTAuditTypes");

            migrationBuilder.DropColumn(
                name: "CoreId",
                table: "AutidTypeTranslates");

            migrationBuilder.DropColumn(
                name: "Language",
                table: "AutidTypeTranslates");

            migrationBuilder.AddColumn<string>(
                name: "AuditTypeName",
                table: "LTAuditTypes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "LTAuditTypes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AuditTypeId",
                table: "AutidTypeTranslates",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LanguageCode",
                table: "AutidTypeTranslates",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AutidTypeTranslates_AuditTypeId",
                table: "AutidTypeTranslates",
                column: "AuditTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_AutidTypeTranslates_LTAuditTypes_AuditTypeId",
                table: "AutidTypeTranslates",
                column: "AuditTypeId",
                principalTable: "LTAuditTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
