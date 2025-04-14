using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddSkillSetResultIdInTrainingRequired : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SkillSetResultId",
                table: "TrainingRequireds",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrainingRequireds_SkillSetResultId",
                table: "TrainingRequireds",
                column: "SkillSetResultId");

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingRequireds_SkillSetResults_SkillSetResultId",
                table: "TrainingRequireds",
                column: "SkillSetResultId",
                principalTable: "SkillSetResults",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrainingRequireds_SkillSetResults_SkillSetResultId",
                table: "TrainingRequireds");

            migrationBuilder.DropIndex(
                name: "IX_TrainingRequireds_SkillSetResultId",
                table: "TrainingRequireds");

            migrationBuilder.DropColumn(
                name: "SkillSetResultId",
                table: "TrainingRequireds");
        }
    }
}
