using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class parentIdinTodolistTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "Todolists",
                maxLength: 95,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ParentId",
                table: "Todolists",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Todolists_ParentId",
                table: "Todolists",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Todolists_Todolists_ParentId",
                table: "Todolists",
                column: "ParentId",
                principalTable: "Todolists",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Todolists_Todolists_ParentId",
                table: "Todolists");

            migrationBuilder.DropIndex(
                name: "IX_Todolists_ParentId",
                table: "Todolists");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "Todolists");

            migrationBuilder.DropColumn(
                name: "ParentId",
                table: "Todolists");
        }
    }
}
