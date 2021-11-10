using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addfieldinAudit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CustomerName",
                table: "InternalAuditSchedules",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SupplierName",
                table: "InternalAuditSchedules",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CustomerName",
                table: "InternalAuditSchedules");

            migrationBuilder.DropColumn(
                name: "SupplierName",
                table: "InternalAuditSchedules");
        }
    }
}
