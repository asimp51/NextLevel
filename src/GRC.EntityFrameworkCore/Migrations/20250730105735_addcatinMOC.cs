using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addcatinMOC : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MOCCategoryId",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MOCSubCategoryId",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ManagementOfChanges_MOCCategoryId",
                table: "ManagementOfChanges",
                column: "MOCCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ManagementOfChanges_MOCSubCategoryId",
                table: "ManagementOfChanges",
                column: "MOCSubCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_ManagementOfChanges_TypeOfChanges_MOCCategoryId",
                table: "ManagementOfChanges",
                column: "MOCCategoryId",
                principalTable: "TypeOfChanges",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ManagementOfChanges_TypeOfChanges_MOCSubCategoryId",
                table: "ManagementOfChanges",
                column: "MOCSubCategoryId",
                principalTable: "TypeOfChanges",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ManagementOfChanges_TypeOfChanges_MOCCategoryId",
                table: "ManagementOfChanges");

            migrationBuilder.DropForeignKey(
                name: "FK_ManagementOfChanges_TypeOfChanges_MOCSubCategoryId",
                table: "ManagementOfChanges");

            migrationBuilder.DropIndex(
                name: "IX_ManagementOfChanges_MOCCategoryId",
                table: "ManagementOfChanges");

            migrationBuilder.DropIndex(
                name: "IX_ManagementOfChanges_MOCSubCategoryId",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "MOCCategoryId",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "MOCSubCategoryId",
                table: "ManagementOfChanges");
        }
    }
}
