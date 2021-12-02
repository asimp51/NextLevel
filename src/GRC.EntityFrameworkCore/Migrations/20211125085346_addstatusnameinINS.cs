using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addstatusnameinINS : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StatusName",
                table: "InternalAuditSchedules",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StatusName",
                table: "CorrectiveActions",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StatusName",
                table: "InternalAuditSchedules");

            migrationBuilder.DropColumn(
                name: "StatusName",
                table: "CorrectiveActions");
        }
    }
}
