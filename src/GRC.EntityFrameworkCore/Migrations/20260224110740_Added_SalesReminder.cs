using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_SalesReminder : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SalesReminders",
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
                    ReminderType = table.Column<int>(nullable: false),
                    ReminderDate = table.Column<DateTime>(nullable: false),
                    Message = table.Column<string>(nullable: true),
                    Status = table.Column<int>(nullable: false),
                    Priority = table.Column<int>(nullable: false),
                    IsSingle = table.Column<int>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    RecurrenceType = table.Column<int>(nullable: true),
                    RecurrenceEndDate = table.Column<DateTime>(nullable: true),
                    SnoozedUntil = table.Column<DateTime>(nullable: true),
                    CompletedDate = table.Column<DateTime>(nullable: true),
                    SalesVisitId = table.Column<int>(nullable: false),
                    SalesCompanyId = table.Column<int>(nullable: true),
                    SalesWeeklyPlanId = table.Column<int>(nullable: true),
                    UserId = table.Column<long>(nullable: true),
                    SalesTeamId = table.Column<int>(nullable: true),
                    CompletedByUserId = table.Column<long>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesReminders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalesReminders_AbpUsers_CompletedByUserId",
                        column: x => x.CompletedByUserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesReminders_SalesCompanies_SalesCompanyId",
                        column: x => x.SalesCompanyId,
                        principalTable: "SalesCompanies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesReminders_SalesTeams_SalesTeamId",
                        column: x => x.SalesTeamId,
                        principalTable: "SalesTeams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesReminders_SalesVisits_SalesVisitId",
                        column: x => x.SalesVisitId,
                        principalTable: "SalesVisits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SalesReminders_SalesWeeklyPlans_SalesWeeklyPlanId",
                        column: x => x.SalesWeeklyPlanId,
                        principalTable: "SalesWeeklyPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesReminders_AbpUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SalesReminders_CompletedByUserId",
                table: "SalesReminders",
                column: "CompletedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesReminders_SalesCompanyId",
                table: "SalesReminders",
                column: "SalesCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesReminders_SalesTeamId",
                table: "SalesReminders",
                column: "SalesTeamId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesReminders_SalesVisitId",
                table: "SalesReminders",
                column: "SalesVisitId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesReminders_SalesWeeklyPlanId",
                table: "SalesReminders",
                column: "SalesWeeklyPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesReminders_TenantId",
                table: "SalesReminders",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesReminders_UserId",
                table: "SalesReminders",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SalesReminders");
        }
    }
}
