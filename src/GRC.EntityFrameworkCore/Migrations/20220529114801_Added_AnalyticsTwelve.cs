using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_AnalyticsTwelve : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Unit",
                table: "AnayticsCategories",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitName",
                table: "AnayticsCategories",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AnalyticsTwelves",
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
                    Title = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    StartDate = table.Column<DateTime>(nullable: true),
                    EndDate = table.Column<DateTime>(nullable: false),
                    Period = table.Column<string>(nullable: true),
                    UserId = table.Column<long>(nullable: true),
                    OrganizationUnitId = table.Column<long>(nullable: true),
                    HSESiteId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnalyticsTwelves", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnalyticsTwelves_HSESites_HSESiteId",
                        column: x => x.HSESiteId,
                        principalTable: "HSESites",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalyticsTwelves_AbpOrganizationUnits_OrganizationUnitId",
                        column: x => x.OrganizationUnitId,
                        principalTable: "AbpOrganizationUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalyticsTwelves_AbpUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticsTwelves_HSESiteId",
                table: "AnalyticsTwelves",
                column: "HSESiteId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticsTwelves_OrganizationUnitId",
                table: "AnalyticsTwelves",
                column: "OrganizationUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticsTwelves_TenantId",
                table: "AnalyticsTwelves",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticsTwelves_UserId",
                table: "AnalyticsTwelves",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnalyticsTwelves");

            migrationBuilder.DropColumn(
                name: "Unit",
                table: "AnayticsCategories");

            migrationBuilder.DropColumn(
                name: "UnitName",
                table: "AnayticsCategories");
        }
    }
}
