using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addAssignedToInProject : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "AssignedTo",
                table: "Projects",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Projects_AssignedTo",
                table: "Projects",
                column: "AssignedTo");

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_AbpUsers_AssignedTo",
                table: "Projects",
                column: "AssignedTo",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Projects_AbpUsers_AssignedTo",
                table: "Projects");

            migrationBuilder.DropIndex(
                name: "IX_Projects_AssignedTo",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "AssignedTo",
                table: "Projects");
        }
    }
}
