using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_KPIDashboardFilter : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KPIDashboardFilters",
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
                    FirstStartDate = table.Column<DateTime>(nullable: true),
                    SecondStartDate = table.Column<DateTime>(nullable: true),
                    FirstEndDate = table.Column<DateTime>(nullable: true),
                    SecondEndDate = table.Column<DateTime>(nullable: true),
                    UserList = table.Column<string>(nullable: true),
                    ChartType = table.Column<int>(nullable: true),
                    Frequency = table.Column<int>(nullable: true),
                    FirstKPIId = table.Column<int>(nullable: true),
                    SecondKPIId = table.Column<int>(nullable: true),
                    ShowTarget = table.Column<bool>(nullable: false),
                    ShowAverage = table.Column<bool>(nullable: false),
                    ShowValue = table.Column<bool>(nullable: false),
                    ShowComulative = table.Column<string>(nullable: true),
                    Invert = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KPIDashboardFilters", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_KPIDashboardFilters_TenantId",
                table: "KPIDashboardFilters",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KPIDashboardFilters");
        }
    }
}
