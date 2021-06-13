using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_ApplicationComments2140 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "ModuleId",
                table: "ApplicationCommentses",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext CHARACTER SET utf8mb4",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReadState",
                table: "ApplicationCommentses",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReceiverReadState",
                table: "ApplicationCommentses",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "TargetUserId",
                table: "ApplicationCommentses",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UserId",
                table: "ApplicationCommentses",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationCommentses_TargetUserId",
                table: "ApplicationCommentses",
                column: "TargetUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationCommentses_UserId",
                table: "ApplicationCommentses",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationCommentses_AbpUsers_TargetUserId",
                table: "ApplicationCommentses",
                column: "TargetUserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationCommentses_AbpUsers_UserId",
                table: "ApplicationCommentses",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationCommentses_AbpUsers_TargetUserId",
                table: "ApplicationCommentses");

            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationCommentses_AbpUsers_UserId",
                table: "ApplicationCommentses");

            migrationBuilder.DropIndex(
                name: "IX_ApplicationCommentses_TargetUserId",
                table: "ApplicationCommentses");

            migrationBuilder.DropIndex(
                name: "IX_ApplicationCommentses_UserId",
                table: "ApplicationCommentses");

            migrationBuilder.DropColumn(
                name: "ReadState",
                table: "ApplicationCommentses");

            migrationBuilder.DropColumn(
                name: "ReceiverReadState",
                table: "ApplicationCommentses");

            migrationBuilder.DropColumn(
                name: "TargetUserId",
                table: "ApplicationCommentses");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "ApplicationCommentses");

            migrationBuilder.AlterColumn<string>(
                name: "ModuleId",
                table: "ApplicationCommentses",
                type: "longtext CHARACTER SET utf8mb4",
                nullable: true,
                oldClrType: typeof(int));
        }
    }
}
