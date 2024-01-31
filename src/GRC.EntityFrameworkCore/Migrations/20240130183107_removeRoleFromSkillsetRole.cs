using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class removeRoleFromSkillsetRole : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SkillSetRoles_AbpRoles_RoleId",
                table: "SkillSetRoles");

            migrationBuilder.DropIndex(
                name: "IX_SkillSetRoles_RoleId",
                table: "SkillSetRoles");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "SkillSetRoles");

            migrationBuilder.DropColumn(
                name: "RoleName",
                table: "SkillSetRoles");

            migrationBuilder.AddColumn<int>(
                name: "ParentId",
                table: "TrainingRegisters",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ParentId",
                table: "TrainingRegisters");

            migrationBuilder.AddColumn<int>(
                name: "RoleId",
                table: "SkillSetRoles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RoleName",
                table: "SkillSetRoles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SkillSetRoles_RoleId",
                table: "SkillSetRoles",
                column: "RoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_SkillSetRoles_AbpRoles_RoleId",
                table: "SkillSetRoles",
                column: "RoleId",
                principalTable: "AbpRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
