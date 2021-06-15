using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_ProjectResource2446 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "ProjectResources");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "ProjectResources");

            migrationBuilder.AddColumn<int>(
                name: "ImprovementProjectId",
                table: "ProjectResources",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RequiredResouseId",
                table: "ProjectResources",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProjectResources_ImprovementProjectId",
                table: "ProjectResources",
                column: "ImprovementProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectResources_RequiredResouseId",
                table: "ProjectResources",
                column: "RequiredResouseId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectResources_ImprovementProjects_ImprovementProjectId",
                table: "ProjectResources",
                column: "ImprovementProjectId",
                principalTable: "ImprovementProjects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectResources_RequiredResouses_RequiredResouseId",
                table: "ProjectResources",
                column: "RequiredResouseId",
                principalTable: "RequiredResouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProjectResources_ImprovementProjects_ImprovementProjectId",
                table: "ProjectResources");

            migrationBuilder.DropForeignKey(
                name: "FK_ProjectResources_RequiredResouses_RequiredResouseId",
                table: "ProjectResources");

            migrationBuilder.DropIndex(
                name: "IX_ProjectResources_ImprovementProjectId",
                table: "ProjectResources");

            migrationBuilder.DropIndex(
                name: "IX_ProjectResources_RequiredResouseId",
                table: "ProjectResources");

            migrationBuilder.DropColumn(
                name: "ImprovementProjectId",
                table: "ProjectResources");

            migrationBuilder.DropColumn(
                name: "RequiredResouseId",
                table: "ProjectResources");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "ProjectResources",
                type: "longtext CHARACTER SET utf8mb4",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "ProjectResources",
                type: "longtext CHARACTER SET utf8mb4",
                nullable: true);
        }
    }
}
