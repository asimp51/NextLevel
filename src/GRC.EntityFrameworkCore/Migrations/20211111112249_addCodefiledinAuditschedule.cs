using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addCodefiledinAuditschedule : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AuditCode",
                table: "InternalAuditSchedules",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AuditCode",
                table: "InternalAuditSchedules");
        }
    }
}
