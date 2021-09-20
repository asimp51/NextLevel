using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addFkinAllChecklisttable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ChecklistSubClauses_ChecklistMasterId",
                table: "ChecklistSubClauses",
                column: "ChecklistMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_ChecklistQuestions_ChecklistSubClauseId",
                table: "ChecklistQuestions",
                column: "ChecklistSubClauseId");

            migrationBuilder.CreateIndex(
                name: "IX_ChecklistQuestionOrganizationProcesses_ChecklistQuestionId",
                table: "ChecklistQuestionOrganizationProcesses",
                column: "ChecklistQuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_ChecklistQuestionOrganizationProcesses_OrganizationProcessId",
                table: "ChecklistQuestionOrganizationProcesses",
                column: "OrganizationProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_ChecklistMasters_ChecklistDetailId",
                table: "ChecklistMasters",
                column: "ChecklistDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_ChecklistMasters_ChecklistDetails_ChecklistDetailId",
                table: "ChecklistMasters",
                column: "ChecklistDetailId",
                principalTable: "ChecklistDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ChecklistQuestionOrganizationProcesses_ChecklistQuestions_ChecklistQuestionId",
                table: "ChecklistQuestionOrganizationProcesses",
                column: "ChecklistQuestionId",
                principalTable: "ChecklistQuestions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ChecklistQuestionOrganizationProcesses_OrganizationProcesses_OrganizationProcessId",
                table: "ChecklistQuestionOrganizationProcesses",
                column: "OrganizationProcessId",
                principalTable: "OrganizationProcesses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ChecklistQuestions_ChecklistSubClauses_ChecklistSubClauseId",
                table: "ChecklistQuestions",
                column: "ChecklistSubClauseId",
                principalTable: "ChecklistSubClauses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ChecklistSubClauses_ChecklistMasters_ChecklistMasterId",
                table: "ChecklistSubClauses",
                column: "ChecklistMasterId",
                principalTable: "ChecklistMasters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChecklistMasters_ChecklistDetails_ChecklistDetailId",
                table: "ChecklistMasters");

            migrationBuilder.DropForeignKey(
                name: "FK_ChecklistQuestionOrganizationProcesses_ChecklistQuestions_ChecklistQuestionId",
                table: "ChecklistQuestionOrganizationProcesses");

            migrationBuilder.DropForeignKey(
                name: "FK_ChecklistQuestionOrganizationProcesses_OrganizationProcesses_OrganizationProcessId",
                table: "ChecklistQuestionOrganizationProcesses");

            migrationBuilder.DropForeignKey(
                name: "FK_ChecklistQuestions_ChecklistSubClauses_ChecklistSubClauseId",
                table: "ChecklistQuestions");

            migrationBuilder.DropForeignKey(
                name: "FK_ChecklistSubClauses_ChecklistMasters_ChecklistMasterId",
                table: "ChecklistSubClauses");

            migrationBuilder.DropIndex(
                name: "IX_ChecklistSubClauses_ChecklistMasterId",
                table: "ChecklistSubClauses");

            migrationBuilder.DropIndex(
                name: "IX_ChecklistQuestions_ChecklistSubClauseId",
                table: "ChecklistQuestions");

            migrationBuilder.DropIndex(
                name: "IX_ChecklistQuestionOrganizationProcesses_ChecklistQuestionId",
                table: "ChecklistQuestionOrganizationProcesses");

            migrationBuilder.DropIndex(
                name: "IX_ChecklistQuestionOrganizationProcesses_OrganizationProcessId",
                table: "ChecklistQuestionOrganizationProcesses");

            migrationBuilder.DropIndex(
                name: "IX_ChecklistMasters_ChecklistDetailId",
                table: "ChecklistMasters");
        }
    }
}
