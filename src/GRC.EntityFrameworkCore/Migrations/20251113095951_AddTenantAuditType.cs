using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddTenantAuditType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "LTAuditTypes",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "AutidTypeTranslates",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "LTAuditTypes");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "AutidTypeTranslates");
        }
    }
}
