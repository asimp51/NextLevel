using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class SaleVisitmig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppSalesTargets_AppSalesUsers_SalesUserId",
                table: "AppSalesTargets");

            migrationBuilder.DropForeignKey(
                name: "FK_AppSalesVisits_AppSalesUsers_SalesUserId",
                table: "AppSalesVisits");

            migrationBuilder.DropForeignKey(
                name: "FK_AppSalesWeeklyPlans_AppSalesUsers_SalesUserId",
                table: "AppSalesWeeklyPlans");

            migrationBuilder.DropTable(
                name: "AppSalesUsers");

            migrationBuilder.DropIndex(
                name: "IX_AppSalesWeeklyPlans_SalesUserId",
                table: "AppSalesWeeklyPlans");

            migrationBuilder.DropIndex(
                name: "IX_AppSalesVisits_SalesUserId",
                table: "AppSalesVisits");

            migrationBuilder.DropIndex(
                name: "IX_AppSalesTargets_SalesUserId",
                table: "AppSalesTargets");

            migrationBuilder.DropColumn(
                name: "SalesUserId",
                table: "AppSalesWeeklyPlans");

            migrationBuilder.DropColumn(
                name: "SalesUserId",
                table: "AppSalesVisits");

            migrationBuilder.DropColumn(
                name: "DailyVisitTarget",
                table: "AppSalesTargets");

            migrationBuilder.DropColumn(
                name: "EffectiveDate",
                table: "AppSalesTargets");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "AppSalesTargets");

            migrationBuilder.DropColumn(
                name: "NewVisitRatio",
                table: "AppSalesTargets");

            migrationBuilder.DropColumn(
                name: "SalesUserId",
                table: "AppSalesTargets");

            migrationBuilder.DropColumn(
                name: "SuccessRateTarget",
                table: "AppSalesTargets");

            migrationBuilder.DropColumn(
                name: "WeeklyVisitTarget",
                table: "AppSalesTargets");

            migrationBuilder.AddColumn<long>(
                name: "UserId",
                table: "AppSalesWeeklyPlans",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "UserId",
                table: "AppSalesVisits",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<int>(
                name: "LeadAchieved",
                table: "AppSalesTargets",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LeadTarget",
                table: "AppSalesTargets",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "AppSalesTargets",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Period",
                table: "AppSalesTargets",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<decimal>(
                name: "RevenueAchieved",
                table: "AppSalesTargets",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "RevenueTarget",
                table: "AppSalesTargets",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "AppSalesTargets",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TargetType",
                table: "AppSalesTargets",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UserId",
                table: "AppSalesTargets",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VisitAchieved",
                table: "AppSalesTargets",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VisitTarget",
                table: "AppSalesTargets",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "AppSalesTeamMembers",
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
                    UserId = table.Column<long>(nullable: false),
                    SalesTeamId = table.Column<int>(nullable: false),
                    Role = table.Column<string>(maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSalesTeamMembers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppSalesTeamMembers_AppSalesTeams_SalesTeamId",
                        column: x => x.SalesTeamId,
                        principalTable: "AppSalesTeams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AppSalesTeamMembers_AbpUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesWeeklyPlans_UserId",
                table: "AppSalesWeeklyPlans",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesVisits_UserId",
                table: "AppSalesVisits",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesTargets_UserId",
                table: "AppSalesTargets",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesTeamMembers_SalesTeamId",
                table: "AppSalesTeamMembers",
                column: "SalesTeamId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesTeamMembers_TenantId",
                table: "AppSalesTeamMembers",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesTeamMembers_UserId_SalesTeamId",
                table: "AppSalesTeamMembers",
                columns: new[] { "UserId", "SalesTeamId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AppSalesTargets_AbpUsers_UserId",
                table: "AppSalesTargets",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AppSalesVisits_AbpUsers_UserId",
                table: "AppSalesVisits",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AppSalesWeeklyPlans_AbpUsers_UserId",
                table: "AppSalesWeeklyPlans",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppSalesTargets_AbpUsers_UserId",
                table: "AppSalesTargets");

            migrationBuilder.DropForeignKey(
                name: "FK_AppSalesVisits_AbpUsers_UserId",
                table: "AppSalesVisits");

            migrationBuilder.DropForeignKey(
                name: "FK_AppSalesWeeklyPlans_AbpUsers_UserId",
                table: "AppSalesWeeklyPlans");

            migrationBuilder.DropTable(
                name: "AppSalesTeamMembers");

            migrationBuilder.DropIndex(
                name: "IX_AppSalesWeeklyPlans_UserId",
                table: "AppSalesWeeklyPlans");

            migrationBuilder.DropIndex(
                name: "IX_AppSalesVisits_UserId",
                table: "AppSalesVisits");

            migrationBuilder.DropIndex(
                name: "IX_AppSalesTargets_UserId",
                table: "AppSalesTargets");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "AppSalesWeeklyPlans");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "AppSalesVisits");

            migrationBuilder.DropColumn(
                name: "LeadAchieved",
                table: "AppSalesTargets");

            migrationBuilder.DropColumn(
                name: "LeadTarget",
                table: "AppSalesTargets");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "AppSalesTargets");

            migrationBuilder.DropColumn(
                name: "Period",
                table: "AppSalesTargets");

            migrationBuilder.DropColumn(
                name: "RevenueAchieved",
                table: "AppSalesTargets");

            migrationBuilder.DropColumn(
                name: "RevenueTarget",
                table: "AppSalesTargets");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "AppSalesTargets");

            migrationBuilder.DropColumn(
                name: "TargetType",
                table: "AppSalesTargets");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "AppSalesTargets");

            migrationBuilder.DropColumn(
                name: "VisitAchieved",
                table: "AppSalesTargets");

            migrationBuilder.DropColumn(
                name: "VisitTarget",
                table: "AppSalesTargets");

            migrationBuilder.AddColumn<int>(
                name: "SalesUserId",
                table: "AppSalesWeeklyPlans",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SalesUserId",
                table: "AppSalesVisits",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DailyVisitTarget",
                table: "AppSalesTargets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "EffectiveDate",
                table: "AppSalesTargets",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "AppSalesTargets",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "NewVisitRatio",
                table: "AppSalesTargets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SalesUserId",
                table: "AppSalesTargets",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SuccessRateTarget",
                table: "AppSalesTargets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "WeeklyVisitTarget",
                table: "AppSalesTargets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "AppSalesUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeleterUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SalesTeamId = table.Column<int>(type: "int", nullable: true),
                    TenantId = table.Column<int>(type: "int", nullable: true),
                    UserId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSalesUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppSalesUsers_AppSalesTeams_SalesTeamId",
                        column: x => x.SalesTeamId,
                        principalTable: "AppSalesTeams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AppSalesUsers_AbpUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesWeeklyPlans_SalesUserId",
                table: "AppSalesWeeklyPlans",
                column: "SalesUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesVisits_SalesUserId",
                table: "AppSalesVisits",
                column: "SalesUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesTargets_SalesUserId",
                table: "AppSalesTargets",
                column: "SalesUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesUsers_SalesTeamId",
                table: "AppSalesUsers",
                column: "SalesTeamId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesUsers_TenantId",
                table: "AppSalesUsers",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesUsers_UserId",
                table: "AppSalesUsers",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_AppSalesTargets_AppSalesUsers_SalesUserId",
                table: "AppSalesTargets",
                column: "SalesUserId",
                principalTable: "AppSalesUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AppSalesVisits_AppSalesUsers_SalesUserId",
                table: "AppSalesVisits",
                column: "SalesUserId",
                principalTable: "AppSalesUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AppSalesWeeklyPlans_AppSalesUsers_SalesUserId",
                table: "AppSalesWeeklyPlans",
                column: "SalesUserId",
                principalTable: "AppSalesUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
