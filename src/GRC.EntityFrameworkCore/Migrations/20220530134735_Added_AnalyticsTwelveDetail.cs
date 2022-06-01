using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_AnalyticsTwelveDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AnalyticsTwelveDetails",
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
                    Count = table.Column<decimal>(nullable: true),
                    AnalyticsTwelveId = table.Column<int>(nullable: true),
                    AnayticsCategoryId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnalyticsTwelveDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnalyticsTwelveDetails_AnalyticsTwelves_AnalyticsTwelveId",
                        column: x => x.AnalyticsTwelveId,
                        principalTable: "AnalyticsTwelves",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalyticsTwelveDetails_AnayticsCategories_AnayticsCategoryId",
                        column: x => x.AnayticsCategoryId,
                        principalTable: "AnayticsCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticsTwelveDetails_AnalyticsTwelveId",
                table: "AnalyticsTwelveDetails",
                column: "AnalyticsTwelveId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticsTwelveDetails_AnayticsCategoryId",
                table: "AnalyticsTwelveDetails",
                column: "AnayticsCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticsTwelveDetails_TenantId",
                table: "AnalyticsTwelveDetails",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnalyticsTwelveDetails");
        }
    }
}
