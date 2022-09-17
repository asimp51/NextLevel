using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class nullableCategoryIdInContextIssue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContextIssues_IssueCategories_IssueCategoryId",
                table: "ContextIssues");

            migrationBuilder.AlterColumn<int>(
                name: "IssueCategoryId",
                table: "ContextIssues",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_ContextIssues_IssueCategories_IssueCategoryId",
                table: "ContextIssues",
                column: "IssueCategoryId",
                principalTable: "IssueCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContextIssues_IssueCategories_IssueCategoryId",
                table: "ContextIssues");

            migrationBuilder.AlterColumn<int>(
                name: "IssueCategoryId",
                table: "ContextIssues",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ContextIssues_IssueCategories_IssueCategoryId",
                table: "ContextIssues",
                column: "IssueCategoryId",
                principalTable: "IssueCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
