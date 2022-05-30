using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_AnalyticReportDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AnalyticReportDetails",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationTime = table.Column<DateTime>(nullable: false),
                    CreatorUserId = table.Column<long>(nullable: true),
                    TenantId = table.Column<int>(nullable: true),
                    AnalyticReportId = table.Column<int>(nullable: true),
                    AnayticsCategoryId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnalyticReportDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnalyticReportDetails_AnalyticReports_AnalyticReportId",
                        column: x => x.AnalyticReportId,
                        principalTable: "AnalyticReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalyticReportDetails_AnayticsCategories_AnayticsCategoryId",
                        column: x => x.AnayticsCategoryId,
                        principalTable: "AnayticsCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticReportDetails_AnalyticReportId",
                table: "AnalyticReportDetails",
                column: "AnalyticReportId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticReportDetails_AnayticsCategoryId",
                table: "AnalyticReportDetails",
                column: "AnayticsCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticReportDetails_TenantId",
                table: "AnalyticReportDetails",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnalyticReportDetails");
        }
    }
}
