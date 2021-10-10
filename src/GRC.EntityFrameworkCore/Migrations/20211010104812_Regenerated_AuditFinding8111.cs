using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_AuditFinding8111 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Standard",
                table: "AuditFindings",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OrganizationProcessId",
                table: "AuditFindings",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "OrganizationUnitId",
                table: "AuditFindings",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AuditFindings_OrganizationProcessId",
                table: "AuditFindings",
                column: "OrganizationProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditFindings_OrganizationUnitId",
                table: "AuditFindings",
                column: "OrganizationUnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_AuditFindings_OrganizationProcesses_OrganizationProcessId",
                table: "AuditFindings",
                column: "OrganizationProcessId",
                principalTable: "OrganizationProcesses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AuditFindings_AbpOrganizationUnits_OrganizationUnitId",
                table: "AuditFindings",
                column: "OrganizationUnitId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AuditFindings_OrganizationProcesses_OrganizationProcessId",
                table: "AuditFindings");

            migrationBuilder.DropForeignKey(
                name: "FK_AuditFindings_AbpOrganizationUnits_OrganizationUnitId",
                table: "AuditFindings");

            migrationBuilder.DropIndex(
                name: "IX_AuditFindings_OrganizationProcessId",
                table: "AuditFindings");

            migrationBuilder.DropIndex(
                name: "IX_AuditFindings_OrganizationUnitId",
                table: "AuditFindings");

            migrationBuilder.DropColumn(
                name: "OrganizationProcessId",
                table: "AuditFindings");

            migrationBuilder.DropColumn(
                name: "OrganizationUnitId",
                table: "AuditFindings");

            migrationBuilder.AlterColumn<string>(
                name: "Standard",
                table: "AuditFindings",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldNullable: true);
        }
    }
}
