using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_ProjectFileWorkflow3268 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProjectFileId",
                table: "ProjectFileWorkflows",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProjectFileWorkflows_ProjectFileId",
                table: "ProjectFileWorkflows",
                column: "ProjectFileId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectFileWorkflows_ProjectFiles_ProjectFileId",
                table: "ProjectFileWorkflows",
                column: "ProjectFileId",
                principalTable: "ProjectFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProjectFileWorkflows_ProjectFiles_ProjectFileId",
                table: "ProjectFileWorkflows");

            migrationBuilder.DropIndex(
                name: "IX_ProjectFileWorkflows_ProjectFileId",
                table: "ProjectFileWorkflows");

            migrationBuilder.DropColumn(
                name: "ProjectFileId",
                table: "ProjectFileWorkflows");
        }
    }
}
