using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_SkillSetTraining : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SkillSetTrainings",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenantId = table.Column<int>(nullable: true),
                    IsRequired = table.Column<bool>(nullable: false),
                    SkillSetId = table.Column<int>(nullable: true),
                    TrainingId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkillSetTrainings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SkillSetTrainings_SkillSets_SkillSetId",
                        column: x => x.SkillSetId,
                        principalTable: "SkillSets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SkillSetTrainings_Trainings_TrainingId",
                        column: x => x.TrainingId,
                        principalTable: "Trainings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SkillSetTrainings_SkillSetId",
                table: "SkillSetTrainings",
                column: "SkillSetId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillSetTrainings_TenantId",
                table: "SkillSetTrainings",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillSetTrainings_TrainingId",
                table: "SkillSetTrainings",
                column: "TrainingId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SkillSetTrainings");
        }
    }
}
