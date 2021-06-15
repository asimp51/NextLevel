using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_ImprovementProject2019 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProjectSubTypeId",
                table: "ImprovementProjects",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProjectTypeId",
                table: "ImprovementProjects",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ImprovementProjects_ProjectSubTypeId",
                table: "ImprovementProjects",
                column: "ProjectSubTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ImprovementProjects_ProjectTypeId",
                table: "ImprovementProjects",
                column: "ProjectTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ImprovementProjects_ProjectSubTypes_ProjectSubTypeId",
                table: "ImprovementProjects",
                column: "ProjectSubTypeId",
                principalTable: "ProjectSubTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ImprovementProjects_ProjectTypes_ProjectTypeId",
                table: "ImprovementProjects",
                column: "ProjectTypeId",
                principalTable: "ProjectTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ImprovementProjects_ProjectSubTypes_ProjectSubTypeId",
                table: "ImprovementProjects");

            migrationBuilder.DropForeignKey(
                name: "FK_ImprovementProjects_ProjectTypes_ProjectTypeId",
                table: "ImprovementProjects");

            migrationBuilder.DropIndex(
                name: "IX_ImprovementProjects_ProjectSubTypeId",
                table: "ImprovementProjects");

            migrationBuilder.DropIndex(
                name: "IX_ImprovementProjects_ProjectTypeId",
                table: "ImprovementProjects");

            migrationBuilder.DropColumn(
                name: "ProjectSubTypeId",
                table: "ImprovementProjects");

            migrationBuilder.DropColumn(
                name: "ProjectTypeId",
                table: "ImprovementProjects");
        }
    }
}
