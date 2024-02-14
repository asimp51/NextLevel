using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addSkillSetIdInTrainingRequired : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SkillSetId",
                table: "TrainingRequireds",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrainingRequireds_SkillSetId",
                table: "TrainingRequireds",
                column: "SkillSetId");

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingRequireds_SkillSets_SkillSetId",
                table: "TrainingRequireds",
                column: "SkillSetId",
                principalTable: "SkillSets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrainingRequireds_SkillSets_SkillSetId",
                table: "TrainingRequireds");

            migrationBuilder.DropIndex(
                name: "IX_TrainingRequireds_SkillSetId",
                table: "TrainingRequireds");

            migrationBuilder.DropColumn(
                name: "SkillSetId",
                table: "TrainingRequireds");
        }
    }
}
