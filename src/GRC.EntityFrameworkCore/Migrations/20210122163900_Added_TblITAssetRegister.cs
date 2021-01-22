using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_TblITAssetRegister : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblITAssetRegisters",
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
                    AssetName = table.Column<string>(nullable: false),
                    AssetClassification = table.Column<int>(nullable: false),
                    Confidentiality = table.Column<int>(nullable: false),
                    Integrity = table.Column<int>(nullable: false),
                    Availability = table.Column<int>(nullable: false),
                    AssetValue = table.Column<int>(nullable: false),
                    ModerateValue = table.Column<int>(nullable: false),
                    AssetCategoryId = table.Column<int>(nullable: false),
                    AssetSubCategoryId = table.Column<int>(nullable: false),
                    AssetOwnerId = table.Column<long>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblITAssetRegisters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblITAssetRegisters_tblITAssetCategories_AssetCategoryId",
                        column: x => x.AssetCategoryId,
                        principalTable: "tblITAssetCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblITAssetRegisters_AbpUsers_AssetOwnerId",
                        column: x => x.AssetOwnerId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblITAssetRegisters_tblITAssetSubCategories_AssetSubCategory~",
                        column: x => x.AssetSubCategoryId,
                        principalTable: "tblITAssetSubCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblITAssetRegisters_AssetCategoryId",
                table: "tblITAssetRegisters",
                column: "AssetCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_tblITAssetRegisters_AssetOwnerId",
                table: "tblITAssetRegisters",
                column: "AssetOwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_tblITAssetRegisters_AssetSubCategoryId",
                table: "tblITAssetRegisters",
                column: "AssetSubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_tblITAssetRegisters_TenantId",
                table: "tblITAssetRegisters",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblITAssetRegisters");
        }
    }
}
