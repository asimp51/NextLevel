using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_ImprovementProject3308 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "DepartmentId",
                table: "ImprovementProjects",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsTeam",
                table: "ImprovementProjects",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<long>(
                name: "ResponsibilityId",
                table: "ImprovementProjects",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ImprovementProjects_DepartmentId",
                table: "ImprovementProjects",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ImprovementProjects_ResponsibilityId",
                table: "ImprovementProjects",
                column: "ResponsibilityId");

            migrationBuilder.AddForeignKey(
                name: "FK_ImprovementProjects_AbpOrganizationUnits_DepartmentId",
                table: "ImprovementProjects",
                column: "DepartmentId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ImprovementProjects_AbpUsers_ResponsibilityId",
                table: "ImprovementProjects",
                column: "ResponsibilityId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ImprovementProjects_AbpOrganizationUnits_DepartmentId",
                table: "ImprovementProjects");

            migrationBuilder.DropForeignKey(
                name: "FK_ImprovementProjects_AbpUsers_ResponsibilityId",
                table: "ImprovementProjects");

            migrationBuilder.DropIndex(
                name: "IX_ImprovementProjects_DepartmentId",
                table: "ImprovementProjects");

            migrationBuilder.DropIndex(
                name: "IX_ImprovementProjects_ResponsibilityId",
                table: "ImprovementProjects");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "ImprovementProjects");

            migrationBuilder.DropColumn(
                name: "IsTeam",
                table: "ImprovementProjects");

            migrationBuilder.DropColumn(
                name: "ResponsibilityId",
                table: "ImprovementProjects");
        }
    }
}
