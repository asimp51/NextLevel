using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_TblHSEHazardSubCategory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblHSEHazardSubCategories",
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
                    HazardSubCategoryName = table.Column<string>(nullable: false),
                    HazardCategoryId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblHSEHazardSubCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblHSEHazardSubCategories_tblHSEHazardCategories_HazardCateg~",
                        column: x => x.HazardCategoryId,
                        principalTable: "tblHSEHazardCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblHSEHazardSubCategories_HazardCategoryId",
                table: "tblHSEHazardSubCategories",
                column: "HazardCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_tblHSEHazardSubCategories_TenantId",
                table: "tblHSEHazardSubCategories",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblHSEHazardSubCategories");
        }
    }
}
