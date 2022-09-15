using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addOUinContextIssue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_ContextIssues_IssueTypes_IssueTypeId",
            //    table: "ContextIssues");

            //migrationBuilder.DropIndex(
            //    name: "IX_ContextIssues_IssueTypeId",
            //    table: "ContextIssues");

            migrationBuilder.AddColumn<long>(
                name: "OrganizationUnitId",
                table: "ContextIssues",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContextIssues_OrganizationUnitId",
                table: "ContextIssues",
                column: "OrganizationUnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_ContextIssues_AbpOrganizationUnits_OrganizationUnitId",
                table: "ContextIssues",
                column: "OrganizationUnitId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContextIssues_AbpOrganizationUnits_OrganizationUnitId",
                table: "ContextIssues");

            migrationBuilder.DropIndex(
                name: "IX_ContextIssues_OrganizationUnitId",
                table: "ContextIssues");

            migrationBuilder.DropColumn(
                name: "OrganizationUnitId",
                table: "ContextIssues");

            //migrationBuilder.CreateIndex(
            //    name: "IX_ContextIssues_IssueTypeId",
            //    table: "ContextIssues",
            //    column: "IssueTypeId");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_ContextIssues_IssueTypes_IssueTypeId",
            //    table: "ContextIssues",
            //    column: "IssueTypeId",
            //    principalTable: "IssueTypes",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Restrict);
        }
    }
}
