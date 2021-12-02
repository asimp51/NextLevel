using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addstatusnameinfinding : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "AuditFindings",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StatusName",
                table: "AuditFindings",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "AuditFindings");

            migrationBuilder.DropColumn(
                name: "StatusName",
                table: "AuditFindings");
        }
    }
}
