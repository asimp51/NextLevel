using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class removeNotifieduserInRecordPermission : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecordPermissions_AbpPermissions_PermissionId",
                table: "RecordPermissions");

            migrationBuilder.DropIndex(
                name: "IX_RecordPermissions_PermissionId",
                table: "RecordPermissions");

            migrationBuilder.DropColumn(
                name: "NotifiedUsers",
                table: "RecordPermissions");

            migrationBuilder.DropColumn(
                name: "PermissionId",
                table: "RecordPermissions");

            migrationBuilder.AddColumn<string>(
                name: "PermissioName",
                table: "RecordPermissions",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PermissioName",
                table: "RecordPermissions");

            migrationBuilder.AddColumn<string>(
                name: "NotifiedUsers",
                table: "RecordPermissions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "PermissionId",
                table: "RecordPermissions",
                type: "bigint",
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
    }
}
