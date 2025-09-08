using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addResourceFieldsInVendor : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BackupResource",
                table: "Vendors",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrimaryResource",
                table: "Vendors",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BackupResource",
                table: "Vendors");

            migrationBuilder.DropColumn(
                name: "PrimaryResource",
                table: "Vendors");
        }
    }
}
