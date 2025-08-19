using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_SalesTarget : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SalesTargets",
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
                    To = table.Column<DateTime>(nullable: true),
                    From = table.Column<DateTime>(nullable: true),
                    Period = table.Column<DateTime>(nullable: true),
                    TargetType = table.Column<int>(nullable: true),
                    VisitTarget = table.Column<int>(nullable: true),
                    LeadTarget = table.Column<int>(nullable: true),
                    RevenueTarget = table.Column<decimal>(nullable: true),
                    VisitAchieved = table.Column<int>(nullable: true),
                    LeadAchieved = table.Column<int>(nullable: true),
                    RevenueAchieved = table.Column<decimal>(nullable: true),
                    Status = table.Column<int>(nullable: true),
                    Notes = table.Column<string>(nullable: true),
                    UserId = table.Column<long>(nullable: false),
                    SalesTeamId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesTargets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalesTargets_SalesTeams_SalesTeamId",
                        column: x => x.SalesTeamId,
                        principalTable: "SalesTeams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesTargets_AbpUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SalesTargets_SalesTeamId",
                table: "SalesTargets",
                column: "SalesTeamId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesTargets_TenantId",
                table: "SalesTargets",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesTargets_UserId",
                table: "SalesTargets",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SalesTargets");
        }
    }
}
