using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addFieldsInMOC : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DocumentManagementId",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ManagementOfChanges_DocumentManagementId",
                table: "ManagementOfChanges",
                column: "DocumentManagementId");

            migrationBuilder.AddForeignKey(
                name: "FK_ManagementOfChanges_DocumentManagements_DocumentManagementId",
                table: "ManagementOfChanges",
                column: "DocumentManagementId",
                principalTable: "DocumentManagements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ManagementOfChanges_DocumentManagements_DocumentManagementId",
                table: "ManagementOfChanges");

            migrationBuilder.DropIndex(
                name: "IX_ManagementOfChanges_DocumentManagementId",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "DocumentManagementId",
                table: "ManagementOfChanges");
        }
    }
}
