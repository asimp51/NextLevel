using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addSkillSetIdInSkillSetResult : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SkillSetId",
                table: "SkillSetResults",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SkillSetResults_SkillSetId",
                table: "SkillSetResults",
                column: "SkillSetId");

            migrationBuilder.AddForeignKey(
                name: "FK_SkillSetResults_SkillSets_SkillSetId",
                table: "SkillSetResults",
                column: "SkillSetId",
                principalTable: "SkillSets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SkillSetResults_SkillSets_SkillSetId",
                table: "SkillSetResults");

            migrationBuilder.DropIndex(
                name: "IX_SkillSetResults_SkillSetId",
                table: "SkillSetResults");

            migrationBuilder.DropColumn(
                name: "SkillSetId",
                table: "SkillSetResults");
        }
    }
}
