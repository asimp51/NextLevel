using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddVendorFieldinMOC : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SoftwareId",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VendorId",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ManagementOfChanges_SoftwareId",
                table: "ManagementOfChanges",
                column: "SoftwareId");

            migrationBuilder.CreateIndex(
                name: "IX_ManagementOfChanges_VendorId",
                table: "ManagementOfChanges",
                column: "VendorId");

            migrationBuilder.AddForeignKey(
                name: "FK_ManagementOfChanges_BCSoftwares_SoftwareId",
                table: "ManagementOfChanges",
                column: "SoftwareId",
                principalTable: "BCSoftwares",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ManagementOfChanges_Vendors_VendorId",
                table: "ManagementOfChanges",
                column: "VendorId",
                principalTable: "Vendors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ManagementOfChanges_BCSoftwares_SoftwareId",
                table: "ManagementOfChanges");

            migrationBuilder.DropForeignKey(
                name: "FK_ManagementOfChanges_Vendors_VendorId",
                table: "ManagementOfChanges");

            migrationBuilder.DropIndex(
                name: "IX_ManagementOfChanges_SoftwareId",
                table: "ManagementOfChanges");

            migrationBuilder.DropIndex(
                name: "IX_ManagementOfChanges_VendorId",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "SoftwareId",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "VendorId",
                table: "ManagementOfChanges");
        }
    }
}
