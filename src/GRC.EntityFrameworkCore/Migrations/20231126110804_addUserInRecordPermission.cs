using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addUserInRecordPermission : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "UserId",
                table: "RecordPermissions",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RecordPermissions_UserId",
                table: "RecordPermissions",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_RecordPermissions_AbpUsers_UserId",
                table: "RecordPermissions",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecordPermissions_AbpUsers_UserId",
                table: "RecordPermissions");

            migrationBuilder.DropIndex(
                name: "IX_RecordPermissions_UserId",
                table: "RecordPermissions");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "RecordPermissions");
        }
    }
}
