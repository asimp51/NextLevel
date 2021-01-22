using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_TblITAssetSubCategory1393 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblITAssetSubCategories_tblAssetCategories_TblAssetCategoryId",
                table: "tblITAssetSubCategories");

            migrationBuilder.DropIndex(
                name: "IX_tblITAssetSubCategories_TblAssetCategoryId",
                table: "tblITAssetSubCategories");

            migrationBuilder.DropColumn(
                name: "TblAssetCategoryId",
                table: "tblITAssetSubCategories");

            migrationBuilder.AddColumn<int>(
                name: "AssetCategoryId",
                table: "tblITAssetSubCategories",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_tblITAssetSubCategories_AssetCategoryId",
                table: "tblITAssetSubCategories",
                column: "AssetCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblITAssetSubCategories_tblAssetCategories_AssetCategoryId",
                table: "tblITAssetSubCategories",
                column: "AssetCategoryId",
                principalTable: "tblAssetCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblITAssetSubCategories_tblAssetCategories_AssetCategoryId",
                table: "tblITAssetSubCategories");

            migrationBuilder.DropIndex(
                name: "IX_tblITAssetSubCategories_AssetCategoryId",
                table: "tblITAssetSubCategories");

            migrationBuilder.DropColumn(
                name: "AssetCategoryId",
                table: "tblITAssetSubCategories");

            migrationBuilder.AddColumn<int>(
                name: "TblAssetCategoryId",
                table: "tblITAssetSubCategories",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_tblITAssetSubCategories_TblAssetCategoryId",
                table: "tblITAssetSubCategories",
                column: "TblAssetCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblITAssetSubCategories_tblAssetCategories_TblAssetCategoryId",
                table: "tblITAssetSubCategories",
                column: "TblAssetCategoryId",
                principalTable: "tblAssetCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
