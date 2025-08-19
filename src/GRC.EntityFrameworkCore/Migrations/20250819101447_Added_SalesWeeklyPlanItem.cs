using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_SalesWeeklyPlanItem : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SalesWeeklyPlanItems",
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
                    PlannedDate = table.Column<DateTime>(nullable: true),
                    PlannedTime = table.Column<DateTime>(nullable: true),
                    VisitType = table.Column<int>(nullable: true),
                    IsCompleted = table.Column<bool>(nullable: false),
                    Notes = table.Column<string>(nullable: true),
                    SalesVisitId = table.Column<int>(nullable: true),
                    SalesWeeklyPlanId = table.Column<int>(nullable: true),
                    SalesCompanyId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesWeeklyPlanItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalesWeeklyPlanItems_SalesCompanies_SalesCompanyId",
                        column: x => x.SalesCompanyId,
                        principalTable: "SalesCompanies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesWeeklyPlanItems_SalesVisits_SalesVisitId",
                        column: x => x.SalesVisitId,
                        principalTable: "SalesVisits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesWeeklyPlanItems_SalesWeeklyPlans_SalesWeeklyPlanId",
                        column: x => x.SalesWeeklyPlanId,
                        principalTable: "SalesWeeklyPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SalesWeeklyPlanItems_SalesCompanyId",
                table: "SalesWeeklyPlanItems",
                column: "SalesCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesWeeklyPlanItems_SalesVisitId",
                table: "SalesWeeklyPlanItems",
                column: "SalesVisitId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesWeeklyPlanItems_SalesWeeklyPlanId",
                table: "SalesWeeklyPlanItems",
                column: "SalesWeeklyPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesWeeklyPlanItems_TenantId",
                table: "SalesWeeklyPlanItems",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SalesWeeklyPlanItems");
        }
    }
}
