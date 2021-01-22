using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_TblITAssetSubCategory6728 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblITAssetSubCategories",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    CreationTime = table.Column<DateTime>(nullable: false),
                    CreatorUserId = table.Column<long>(nullable: true),
                    LastModificationTime = table.Column<DateTime>(nullable: true),
                    LastModifierUserId = table.Column<long>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeleterUserId = table.Column<long>(nullable: true),
                    DeletionTime = table.Column<DateTime>(nullable: true),
                    TenantId = table.Column<int>(nullable: true),
                    AssetSubCategoryName = table.Column<string>(nullable: false),
                    TblAssetCategoryId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblITAssetSubCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblITAssetSubCategories_tblAssetCategories_TblAssetCategoryId",
                        column: x => x.TblAssetCategoryId,
                        principalTable: "tblAssetCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblITAssetSubCategories_TblAssetCategoryId",
                table: "tblITAssetSubCategories",
                column: "TblAssetCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_tblITAssetSubCategories_TenantId",
                table: "tblITAssetSubCategories",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblITAssetSubCategories");
        }
    }
}
