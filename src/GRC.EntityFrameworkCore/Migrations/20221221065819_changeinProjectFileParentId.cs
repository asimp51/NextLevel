using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class changeinProjectFileParentId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ProjectFiles_ParentId",
                table: "ProjectFiles",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectFiles_ProjectFiles_ParentId",
                table: "ProjectFiles",
                column: "ParentId",
                principalTable: "ProjectFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProjectFiles_ProjectFiles_ParentId",
                table: "ProjectFiles");

            migrationBuilder.DropIndex(
                name: "IX_ProjectFiles_ParentId",
                table: "ProjectFiles");
        }
    }
}
