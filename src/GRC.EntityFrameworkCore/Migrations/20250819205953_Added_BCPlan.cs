using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_BCPlan : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCPlans",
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
                    Title = table.Column<string>(nullable: false),
                    Description = table.Column<string>(nullable: true),
                    Scope = table.Column<string>(nullable: true),
                    Objective = table.Column<string>(nullable: true),
                    Responsibilities = table.Column<string>(nullable: true),
                    Criteria = table.Column<string>(nullable: true),
                    DisruptionJson = table.Column<string>(nullable: true),
                    LinkedProcess = table.Column<string>(nullable: true),
                    RecoveryStrategies = table.Column<string>(nullable: true),
                    Teams = table.Column<string>(nullable: true),
                    TblTeamId = table.Column<int>(nullable: true),
                    BCRevoveryStrategyId = table.Column<int>(nullable: true),
                    BIProcessId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCPlans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCPlans_BCRevoveryStrategies_BCRevoveryStrategyId",
                        column: x => x.BCRevoveryStrategyId,
                        principalTable: "BCRevoveryStrategies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BCPlans_BIProcesses_BIProcessId",
                        column: x => x.BIProcessId,
                        principalTable: "BIProcesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BCPlans_tblTeams_TblTeamId",
                        column: x => x.TblTeamId,
                        principalTable: "tblTeams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCPlans_BCRevoveryStrategyId",
                table: "BCPlans",
                column: "BCRevoveryStrategyId");

            migrationBuilder.CreateIndex(
                name: "IX_BCPlans_BIProcessId",
                table: "BCPlans",
                column: "BIProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_BCPlans_TblTeamId",
                table: "BCPlans",
                column: "TblTeamId");

            migrationBuilder.CreateIndex(
                name: "IX_BCPlans_TenantId",
                table: "BCPlans",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCPlans");
        }
    }
}
