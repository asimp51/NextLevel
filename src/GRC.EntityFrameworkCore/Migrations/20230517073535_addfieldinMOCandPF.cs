using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addfieldinMOCandPF : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Hierarchy",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OldProjectId",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProjectFileId",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ManagementOfChanges_ProjectFileId",
                table: "ManagementOfChanges",
                column: "ProjectFileId");

            migrationBuilder.AddForeignKey(
                name: "FK_ManagementOfChanges_ProjectFiles_ProjectFileId",
                table: "ManagementOfChanges",
                column: "ProjectFileId",
                principalTable: "ProjectFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ManagementOfChanges_ProjectFiles_ProjectFileId",
                table: "ManagementOfChanges");

            migrationBuilder.DropIndex(
                name: "IX_ManagementOfChanges_ProjectFileId",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "Hierarchy",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "OldProjectId",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "ProjectFileId",
                table: "ManagementOfChanges");
        }
    }
}
