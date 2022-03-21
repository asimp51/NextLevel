using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addChildTabletoDM1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_DocumentChangeRights_DocumentManagementReviewers_DocumentManagementReviewerId",
            //    table: "DocumentChangeRights");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_DocumentManagementReviewers_DocumentManagementReviewers_DocumentManagementReviewerId",
            //    table: "DocumentManagementReviewers");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_DocumentViewRights_DocumentManagementReviewers_DocumentManagementReviewerId",
            //    table: "DocumentViewRights");

            //migrationBuilder.DropIndex(
            //    name: "IX_DocumentViewRights_DocumentManagementReviewerId",
            //    table: "DocumentViewRights");

            //migrationBuilder.DropIndex(
            //    name: "IX_DocumentManagementReviewers_DocumentManagementReviewerId",
            //    table: "DocumentManagementReviewers");

            //migrationBuilder.DropIndex(
            //    name: "IX_DocumentChangeRights_DocumentManagementReviewerId",
            //    table: "DocumentChangeRights");

            //migrationBuilder.DropColumn(
            //    name: "DocumentManagementReviewerId",
            //    table: "DocumentViewRights");

            //migrationBuilder.DropColumn(
            //    name: "DocumentManagementReviewerId",
            //    table: "DocumentManagementReviewers");

            //migrationBuilder.DropColumn(
            //    name: "DocumentManagementReviewerId",
            //    table: "DocumentChangeRights");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<int>(
            //    name: "DocumentManagementReviewerId",
            //    table: "DocumentViewRights",
            //    type: "int",
            //    nullable: true);

            //migrationBuilder.AddColumn<int>(
            //    name: "DocumentManagementReviewerId",
            //    table: "DocumentManagementReviewers",
            //    type: "int",
            //    nullable: true);

            //migrationBuilder.AddColumn<int>(
            //    name: "DocumentManagementReviewerId",
            //    table: "DocumentChangeRights",
            //    type: "int",
            //    nullable: true);

            //migrationBuilder.CreateIndex(
            //    name: "IX_DocumentViewRights_DocumentManagementReviewerId",
            //    table: "DocumentViewRights",
            //    column: "DocumentManagementReviewerId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_DocumentManagementReviewers_DocumentManagementReviewerId",
            //    table: "DocumentManagementReviewers",
            //    column: "DocumentManagementReviewerId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_DocumentChangeRights_DocumentManagementReviewerId",
            //    table: "DocumentChangeRights",
            //    column: "DocumentManagementReviewerId");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_DocumentChangeRights_DocumentManagementReviewers_DocumentManagementReviewerId",
            //    table: "DocumentChangeRights",
            //    column: "DocumentManagementReviewerId",
            //    principalTable: "DocumentManagementReviewers",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Cascade);

            //migrationBuilder.AddForeignKey(
            //    name: "FK_DocumentManagementReviewers_DocumentManagementReviewers_DocumentManagementReviewerId",
            //    table: "DocumentManagementReviewers",
            //    column: "DocumentManagementReviewerId",
            //    principalTable: "DocumentManagementReviewers",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Cascade);

            //migrationBuilder.AddForeignKey(
            //    name: "FK_DocumentViewRights_DocumentManagementReviewers_DocumentManagementReviewerId",
            //    table: "DocumentViewRights",
            //    column: "DocumentManagementReviewerId",
            //    principalTable: "DocumentManagementReviewers",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Cascade);
        }
    }
}
