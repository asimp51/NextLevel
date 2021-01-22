using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_TblITIncidentSubCategory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblITIncidentSubCategories",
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
                    IncidentSubCategory = table.Column<string>(nullable: false),
                    IncidentCategoryId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblITIncidentSubCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblITIncidentSubCategories_tblITIncidentCategories_IncidentC~",
                        column: x => x.IncidentCategoryId,
                        principalTable: "tblITIncidentCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblITIncidentSubCategories_IncidentCategoryId",
                table: "tblITIncidentSubCategories",
                column: "IncidentCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_tblITIncidentSubCategories_TenantId",
                table: "tblITIncidentSubCategories",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblITIncidentSubCategories");
        }
    }
}
