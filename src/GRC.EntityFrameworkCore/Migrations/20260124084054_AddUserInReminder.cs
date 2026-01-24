using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddUserInReminder : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "UserId",
                table: "ApplicationReminders",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationReminders_UserId",
                table: "ApplicationReminders",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationReminders_AbpUsers_UserId",
                table: "ApplicationReminders",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationReminders_AbpUsers_UserId",
                table: "ApplicationReminders");

            migrationBuilder.DropIndex(
                name: "IX_ApplicationReminders_UserId",
                table: "ApplicationReminders");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "ApplicationReminders");
        }
    }
}
