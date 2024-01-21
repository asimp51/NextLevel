using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class MakeSkillsetCategoryTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CompetencyMatrixId",
                table: "SkillSets",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SkillsetCategoryId",
                table: "SkillSets",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SkillSets_SkillsetCategoryId",
                table: "SkillSets",
                column: "SkillsetCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_SkillSets_SkillsetCategories_SkillsetCategoryId",
                table: "SkillSets",
                column: "SkillsetCategoryId",
                principalTable: "SkillsetCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SkillSets_SkillsetCategories_SkillsetCategoryId",
                table: "SkillSets");

            migrationBuilder.DropIndex(
                name: "IX_SkillSets_SkillsetCategoryId",
                table: "SkillSets");

            migrationBuilder.DropColumn(
                name: "CompetencyMatrixId",
                table: "SkillSets");

            migrationBuilder.DropColumn(
                name: "SkillsetCategoryId",
                table: "SkillSets");
        }
    }
}
