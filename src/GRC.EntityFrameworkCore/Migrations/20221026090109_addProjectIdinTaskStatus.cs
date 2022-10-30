using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addProjectIdinTaskStatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProjectId",
                table: "TaskStatuses",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TaskStatuses_ProjectId",
                table: "TaskStatuses",
                column: "ProjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_TaskStatuses_Projects_ProjectId",
                table: "TaskStatuses",
                column: "ProjectId",
                principalTable: "Projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TaskStatuses_Projects_ProjectId",
                table: "TaskStatuses");

            migrationBuilder.DropIndex(
                name: "IX_TaskStatuses_ProjectId",
                table: "TaskStatuses");

            migrationBuilder.DropColumn(
                name: "ProjectId",
                table: "TaskStatuses");
        }
    }
}
