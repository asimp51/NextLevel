using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addChildTabletoDM : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<int>(
            //    name: "DocumentManagementReviewerId",
            //    table: "DocumentViewRights",
            //    nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DocumentManagementReviewerId",
                table: "DocumentManagementReviewers",
                nullable: true);

            //migrationBuilder.AddColumn<int>(
            //    name: "DocumentManagementReviewerId",
            //    table: "DocumentChangeRights",
            //    nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DocumentViewRights_DocumentManagementId",
                table: "DocumentViewRights",
                column: "DocumentManagementId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_DocumentViewRights_DocumentManagementReviewerId",
            //    table: "DocumentViewRights",
            //    column: "DocumentManagementReviewerId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentManagementReviewers_DocumentManagementId",
                table: "DocumentManagementReviewers",
                column: "DocumentManagementId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentManagementReviewers_DocumentManagementReviewerId",
                table: "DocumentManagementReviewers",
                column: "DocumentManagementReviewerId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentChangeRights_DocumentManagementId",
                table: "DocumentChangeRights",
                column: "DocumentManagementId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_DocumentChangeRights_DocumentManagementReviewerId",
            //    table: "DocumentChangeRights",
            //    column: "DocumentManagementReviewerId");

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentChangeRights_DocumentManagements_DocumentManagementId",
                table: "DocumentChangeRights",
                column: "DocumentManagementId",
                principalTable: "DocumentManagements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            //migrationBuilder.AddForeignKey(
            //    name: "FK_DocumentChangeRights_DocumentManagementReviewers_DocumentManagementReviewerId",
            //    table: "DocumentChangeRights",
            //    column: "DocumentManagementReviewerId",
            //    principalTable: "DocumentManagementReviewers",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentManagementReviewers_DocumentManagements_DocumentManagementId",
                table: "DocumentManagementReviewers",
                column: "DocumentManagementId",
                principalTable: "DocumentManagements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            //migrationBuilder.AddForeignKey(
            //    name: "FK_DocumentManagementReviewers_DocumentManagementReviewers_DocumentManagementReviewerId",
            //    table: "DocumentManagementReviewers",
            //    column: "DocumentManagementReviewerId",
            //    principalTable: "DocumentManagementReviewers",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentViewRights_DocumentManagements_DocumentManagementId",
                table: "DocumentViewRights",
                column: "DocumentManagementId",
                principalTable: "DocumentManagements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            //migrationBuilder.AddForeignKey(
            //    name: "FK_DocumentViewRights_DocumentManagementReviewers_DocumentManagementReviewerId",
            //    table: "DocumentViewRights",
            //    column: "DocumentManagementReviewerId",
            //    principalTable: "DocumentManagementReviewers",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DocumentChangeRights_DocumentManagements_DocumentManagementId",
                table: "DocumentChangeRights");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_DocumentChangeRights_DocumentManagementReviewers_DocumentManagementReviewerId",
            //    table: "DocumentChangeRights");

            migrationBuilder.DropForeignKey(
                name: "FK_DocumentManagementReviewers_DocumentManagements_DocumentManagementId",
                table: "DocumentManagementReviewers");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_DocumentManagementReviewers_DocumentManagementReviewers_DocumentManagementReviewerId",
            //    table: "DocumentManagementReviewers");

            migrationBuilder.DropForeignKey(
                name: "FK_DocumentViewRights_DocumentManagements_DocumentManagementId",
                table: "DocumentViewRights");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_DocumentViewRights_DocumentManagementReviewers_DocumentManagementReviewerId",
            //    table: "DocumentViewRights");

            migrationBuilder.DropIndex(
                name: "IX_DocumentViewRights_DocumentManagementId",
                table: "DocumentViewRights");

            //migrationBuilder.DropIndex(
            //    name: "IX_DocumentViewRights_DocumentManagementReviewerId",
            //    table: "DocumentViewRights");

            migrationBuilder.DropIndex(
                name: "IX_DocumentManagementReviewers_DocumentManagementId",
                table: "DocumentManagementReviewers");

            migrationBuilder.DropIndex(
                name: "IX_DocumentManagementReviewers_DocumentManagementReviewerId",
                table: "DocumentManagementReviewers");

            migrationBuilder.DropIndex(
                name: "IX_DocumentChangeRights_DocumentManagementId",
                table: "DocumentChangeRights");

            //migrationBuilder.DropIndex(
            //    name: "IX_DocumentChangeRights_DocumentManagementReviewerId",
            //    table: "DocumentChangeRights");

            //migrationBuilder.DropColumn(
            //    name: "DocumentManagementReviewerId",
            //    table: "DocumentViewRights");

            migrationBuilder.DropColumn(
                name: "DocumentManagementReviewerId",
                table: "DocumentManagementReviewers");

            //migrationBuilder.DropColumn(
            //    name: "DocumentManagementReviewerId",
            //    table: "DocumentChangeRights");
        }
    }
}
