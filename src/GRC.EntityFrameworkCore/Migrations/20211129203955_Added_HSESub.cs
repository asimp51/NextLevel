using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_HSESub : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HSESubs",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationTime = table.Column<DateTime>(nullable: false),
                    CreatorUserId = table.Column<long>(nullable: true),
                    LastModificationTime = table.Column<DateTime>(nullable: true),
                    LastModifierUserId = table.Column<long>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeleterUserId = table.Column<long>(nullable: true),
                    DeletionTime = table.Column<DateTime>(nullable: true),
                    TenantId = table.Column<int>(nullable: true),
                    HSEMainId = table.Column<int>(nullable: true),
                    Unit = table.Column<string>(nullable: true),
                    HSECategoryId = table.Column<int>(nullable: true),
                    HSESiteId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HSESubs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HSESubs_HSECategories_HSECategoryId",
                        column: x => x.HSECategoryId,
                        principalTable: "HSECategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HSESubs_HSESites_HSESiteId",
                        column: x => x.HSESiteId,
                        principalTable: "HSESites",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HSESubs_HSECategoryId",
                table: "HSESubs",
                column: "HSECategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_HSESubs_HSESiteId",
                table: "HSESubs",
                column: "HSESiteId");

            migrationBuilder.CreateIndex(
                name: "IX_HSESubs_TenantId",
                table: "HSESubs",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HSESubs");
        }
    }
}
