using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class changesInRecordPermissiontable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecordPermissions_AbpUsers_UserId",
                table: "RecordPermissions");

            migrationBuilder.DropIndex(
                name: "IX_RecordPermissions_UserId",
                table: "RecordPermissions");

            migrationBuilder.DropColumn(
                name: "Create",
                table: "RecordPermissions");

            migrationBuilder.DropColumn(
                name: "Delete",
                table: "RecordPermissions");

            migrationBuilder.DropColumn(
                name: "Edit",
                table: "RecordPermissions");

            migrationBuilder.DropColumn(
                name: "Edited",
                table: "RecordPermissions");

            migrationBuilder.DropColumn(
                name: "Filled",
                table: "RecordPermissions");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "RecordPermissions");

            migrationBuilder.DropColumn(
                name: "View",
                table: "RecordPermissions");

            migrationBuilder.AddColumn<long>(
                name: "PermissionId",
                table: "RecordPermissions",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_RecordPermissions_PermissionId",
                table: "RecordPermissions",
                column: "PermissionId");

            migrationBuilder.AddForeignKey(
                name: "FK_RecordPermissions_AbpPermissions_PermissionId",
                table: "RecordPermissions",
                column: "PermissionId",
                principalTable: "AbpPermissions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecordPermissions_AbpPermissions_PermissionId",
                table: "RecordPermissions");

            migrationBuilder.DropIndex(
                name: "IX_RecordPermissions_PermissionId",
                table: "RecordPermissions");

            migrationBuilder.DropColumn(
                name: "PermissionId",
                table: "RecordPermissions");

            migrationBuilder.AddColumn<bool>(
                name: "Create",
                table: "RecordPermissions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Delete",
                table: "RecordPermissions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Edit",
                table: "RecordPermissions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Edited",
                table: "RecordPermissions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Filled",
                table: "RecordPermissions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<long>(
                name: "UserId",
                table: "RecordPermissions",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<bool>(
                name: "View",
                table: "RecordPermissions",
                type: "bit",
                nullable: false,
                defaultValue: false);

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
                onDelete: ReferentialAction.Cascade);
        }
    }
}
