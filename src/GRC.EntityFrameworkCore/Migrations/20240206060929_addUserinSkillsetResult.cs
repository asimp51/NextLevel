using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addUserinSkillsetResult : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "UserId",
                table: "SkillSetResults",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SkillSetResults_UserId",
                table: "SkillSetResults",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_SkillSetResults_AbpUsers_UserId",
                table: "SkillSetResults",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SkillSetResults_AbpUsers_UserId",
                table: "SkillSetResults");

            migrationBuilder.DropIndex(
                name: "IX_SkillSetResults_UserId",
                table: "SkillSetResults");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "SkillSetResults");
        }
    }
}
