using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddPersonnelUserIdToManagementOfChange : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "PersonnelUserId",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ManagementOfChanges_PersonnelUserId",
                table: "ManagementOfChanges",
                column: "PersonnelUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ManagementOfChanges_AbpUsers_PersonnelUserId",
                table: "ManagementOfChanges",
                column: "PersonnelUserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ManagementOfChanges_AbpUsers_PersonnelUserId",
                table: "ManagementOfChanges");

            migrationBuilder.DropIndex(
                name: "IX_ManagementOfChanges_PersonnelUserId",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "PersonnelUserId",
                table: "ManagementOfChanges");
        }
    }
}
