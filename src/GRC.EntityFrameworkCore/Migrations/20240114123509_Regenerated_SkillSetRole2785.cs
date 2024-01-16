using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_SkillSetRole2785 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SkillSetRoles_AbpRoles_RoleId",
                table: "SkillSetRoles");

            migrationBuilder.AlterColumn<int>(
                name: "RoleId",
                table: "SkillSetRoles",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "LTDesignationId",
                table: "SkillSetRoles",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UserId",
                table: "SkillSetRoles",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SkillSetRoles_LTDesignationId",
                table: "SkillSetRoles",
                column: "LTDesignationId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillSetRoles_UserId",
                table: "SkillSetRoles",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_SkillSetRoles_LTDesignations_LTDesignationId",
                table: "SkillSetRoles",
                column: "LTDesignationId",
                principalTable: "LTDesignations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SkillSetRoles_AbpRoles_RoleId",
                table: "SkillSetRoles",
                column: "RoleId",
                principalTable: "AbpRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SkillSetRoles_AbpUsers_UserId",
                table: "SkillSetRoles",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SkillSetRoles_LTDesignations_LTDesignationId",
                table: "SkillSetRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_SkillSetRoles_AbpRoles_RoleId",
                table: "SkillSetRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_SkillSetRoles_AbpUsers_UserId",
                table: "SkillSetRoles");

            migrationBuilder.DropIndex(
                name: "IX_SkillSetRoles_LTDesignationId",
                table: "SkillSetRoles");

            migrationBuilder.DropIndex(
                name: "IX_SkillSetRoles_UserId",
                table: "SkillSetRoles");

            migrationBuilder.DropColumn(
                name: "LTDesignationId",
                table: "SkillSetRoles");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "SkillSetRoles");

            migrationBuilder.AlterColumn<int>(
                name: "RoleId",
                table: "SkillSetRoles",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SkillSetRoles_AbpRoles_RoleId",
                table: "SkillSetRoles",
                column: "RoleId",
                principalTable: "AbpRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
