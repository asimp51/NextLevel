using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addTaskCode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TaskCode",
                table: "Todolists",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContextImpacts_ContextIssueId",
                table: "ContextImpacts",
                column: "ContextIssueId");

            migrationBuilder.AddForeignKey(
                name: "FK_ContextImpacts_ContextIssues_ContextIssueId",
                table: "ContextImpacts",
                column: "ContextIssueId",
                principalTable: "ContextIssues",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContextImpacts_ContextIssues_ContextIssueId",
                table: "ContextImpacts");

            migrationBuilder.DropIndex(
                name: "IX_ContextImpacts_ContextIssueId",
                table: "ContextImpacts");

            migrationBuilder.DropColumn(
                name: "TaskCode",
                table: "Todolists");
        }
    }
}
