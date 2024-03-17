using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class changesinchecklistTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsClauseQuestion",
                table: "ChecklistQuestions",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ParentId",
                table: "ChecklistDetails",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ManagementReviewParticipants_ManagementReviewId",
                table: "ManagementReviewParticipants",
                column: "ManagementReviewId");

            migrationBuilder.CreateIndex(
                name: "IX_ManagementReviewAgendas_ManagementReviewId",
                table: "ManagementReviewAgendas",
                column: "ManagementReviewId");

            migrationBuilder.AddForeignKey(
                name: "FK_ManagementReviewAgendas_ManagementReviews_ManagementReviewId",
                table: "ManagementReviewAgendas",
                column: "ManagementReviewId",
                principalTable: "ManagementReviews",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ManagementReviewParticipants_ManagementReviews_ManagementReviewId",
                table: "ManagementReviewParticipants",
                column: "ManagementReviewId",
                principalTable: "ManagementReviews",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ManagementReviewAgendas_ManagementReviews_ManagementReviewId",
                table: "ManagementReviewAgendas");

            migrationBuilder.DropForeignKey(
                name: "FK_ManagementReviewParticipants_ManagementReviews_ManagementReviewId",
                table: "ManagementReviewParticipants");

            migrationBuilder.DropIndex(
                name: "IX_ManagementReviewParticipants_ManagementReviewId",
                table: "ManagementReviewParticipants");

            migrationBuilder.DropIndex(
                name: "IX_ManagementReviewAgendas_ManagementReviewId",
                table: "ManagementReviewAgendas");

            migrationBuilder.DropColumn(
                name: "IsClauseQuestion",
                table: "ChecklistQuestions");

            migrationBuilder.DropColumn(
                name: "ParentId",
                table: "ChecklistDetails");
        }
    }
}
