using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class DelDesignationfromSkillsettraining : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SkillSetRoles_LTDesignations_LTDesignationId",
                table: "SkillSetRoles");

            migrationBuilder.DropIndex(
                name: "IX_SkillSetRoles_LTDesignationId",
                table: "SkillSetRoles");

            migrationBuilder.DropColumn(
                name: "LTDesignationId",
                table: "SkillSetRoles");

            migrationBuilder.AddColumn<string>(
                name: "RoleName",
                table: "SkillSetRoles",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RoleName",
                table: "SkillSetRoles");

            migrationBuilder.AddColumn<int>(
                name: "LTDesignationId",
                table: "SkillSetRoles",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SkillSetRoles_LTDesignationId",
                table: "SkillSetRoles",
                column: "LTDesignationId");

            migrationBuilder.AddForeignKey(
                name: "FK_SkillSetRoles_LTDesignations_LTDesignationId",
                table: "SkillSetRoles",
                column: "LTDesignationId",
                principalTable: "LTDesignations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
