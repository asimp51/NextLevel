using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addnewdepartmentandTrainingId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "OrganizationUnitId",
                table: "SkillSetRoles",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TrainingId",
                table: "SkillSetRoles",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SkillSetRoles_OrganizationUnitId",
                table: "SkillSetRoles",
                column: "OrganizationUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillSetRoles_TrainingId",
                table: "SkillSetRoles",
                column: "TrainingId");

            migrationBuilder.AddForeignKey(
                name: "FK_SkillSetRoles_AbpOrganizationUnits_OrganizationUnitId",
                table: "SkillSetRoles",
                column: "OrganizationUnitId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SkillSetRoles_Trainings_TrainingId",
                table: "SkillSetRoles",
                column: "TrainingId",
                principalTable: "Trainings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SkillSetRoles_AbpOrganizationUnits_OrganizationUnitId",
                table: "SkillSetRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_SkillSetRoles_Trainings_TrainingId",
                table: "SkillSetRoles");

            migrationBuilder.DropIndex(
                name: "IX_SkillSetRoles_OrganizationUnitId",
                table: "SkillSetRoles");

            migrationBuilder.DropIndex(
                name: "IX_SkillSetRoles_TrainingId",
                table: "SkillSetRoles");

            migrationBuilder.DropColumn(
                name: "OrganizationUnitId",
                table: "SkillSetRoles");

            migrationBuilder.DropColumn(
                name: "TrainingId",
                table: "SkillSetRoles");
        }
    }
}
