using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Add_SalesVisitManager_Module : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppSalesAreas",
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
                    Name = table.Column<string>(maxLength: 200, nullable: false),
                    Description = table.Column<string>(maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSalesAreas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppSalesCompanyTypes",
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
                    Name = table.Column<string>(maxLength: 200, nullable: false),
                    Description = table.Column<string>(maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSalesCompanyTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppSalesServices",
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
                    Name = table.Column<string>(maxLength: 200, nullable: false),
                    Category = table.Column<string>(maxLength: 100, nullable: true),
                    Description = table.Column<string>(maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSalesServices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppSalesTeams",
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
                    Name = table.Column<string>(maxLength: 200, nullable: false),
                    Description = table.Column<string>(maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    ManagerId = table.Column<long>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSalesTeams", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppSalesTeams_AbpUsers_ManagerId",
                        column: x => x.ManagerId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AppSalesCompanies",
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
                    Name = table.Column<string>(maxLength: 200, nullable: false),
                    SalesAreaId = table.Column<int>(nullable: true),
                    SalesCompanyTypeId = table.Column<int>(nullable: true),
                    Address = table.Column<string>(maxLength: 500, nullable: true),
                    ContactPerson = table.Column<string>(maxLength: 200, nullable: true),
                    Designation = table.Column<string>(maxLength: 200, nullable: true),
                    Phone = table.Column<string>(maxLength: 50, nullable: true),
                    Email = table.Column<string>(maxLength: 200, nullable: true),
                    InterestLevel = table.Column<int>(nullable: false),
                    Latitude = table.Column<double>(nullable: true),
                    Longitude = table.Column<double>(nullable: true),
                    LastVisitDate = table.Column<DateTime>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    Notes = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSalesCompanies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppSalesCompanies_AppSalesAreas_SalesAreaId",
                        column: x => x.SalesAreaId,
                        principalTable: "AppSalesAreas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AppSalesCompanies_AppSalesCompanyTypes_SalesCompanyTypeId",
                        column: x => x.SalesCompanyTypeId,
                        principalTable: "AppSalesCompanyTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AppSalesUsers",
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
                    SalesTeamId = table.Column<int>(nullable: true),
                    Role = table.Column<string>(maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(nullable: false)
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

            migrationBuilder.CreateTable(
                name: "AppSalesTargets",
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
                    SalesUserId = table.Column<int>(nullable: true),
                    SalesTeamId = table.Column<int>(nullable: true),
                    WeeklyVisitTarget = table.Column<int>(nullable: false),
                    DailyVisitTarget = table.Column<int>(nullable: false),
                    NewVisitRatio = table.Column<int>(nullable: false),
                    SuccessRateTarget = table.Column<int>(nullable: false),
                    EffectiveDate = table.Column<DateTime>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSalesTargets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppSalesTargets_AppSalesTeams_SalesTeamId",
                        column: x => x.SalesTeamId,
                        principalTable: "AppSalesTeams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AppSalesTargets_AppSalesUsers_SalesUserId",
                        column: x => x.SalesUserId,
                        principalTable: "AppSalesUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AppSalesVisits",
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
                    VisitDate = table.Column<DateTime>(nullable: false),
                    SalesUserId = table.Column<int>(nullable: false),
                    SalesCompanyId = table.Column<int>(nullable: false),
                    VisitType = table.Column<string>(maxLength: 50, nullable: false),
                    Outcome = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSalesVisits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppSalesVisits_AppSalesCompanies_SalesCompanyId",
                        column: x => x.SalesCompanyId,
                        principalTable: "AppSalesCompanies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AppSalesVisits_AppSalesUsers_SalesUserId",
                        column: x => x.SalesUserId,
                        principalTable: "AppSalesUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AppSalesWeeklyPlans",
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
                    WeekStartDate = table.Column<DateTime>(nullable: false),
                    WeekEndDate = table.Column<DateTime>(nullable: false),
                    SalesUserId = table.Column<int>(nullable: false),
                    DailyVisitTarget = table.Column<int>(nullable: false),
                    NewVisitRatio = table.Column<int>(nullable: false),
                    OptimizeRoute = table.Column<bool>(nullable: false),
                    Status = table.Column<string>(nullable: true),
                    Notes = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSalesWeeklyPlans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppSalesWeeklyPlans_AppSalesUsers_SalesUserId",
                        column: x => x.SalesUserId,
                        principalTable: "AppSalesUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AppSalesVisitServices",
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
                    SalesVisitId = table.Column<int>(nullable: false),
                    SalesServiceId = table.Column<int>(nullable: false),
                    IsDiscussed = table.Column<bool>(nullable: false),
                    Notes = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSalesVisitServices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppSalesVisitServices_AppSalesServices_SalesServiceId",
                        column: x => x.SalesServiceId,
                        principalTable: "AppSalesServices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AppSalesVisitServices_AppSalesVisits_SalesVisitId",
                        column: x => x.SalesVisitId,
                        principalTable: "AppSalesVisits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AppSalesWeeklyPlanItems",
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
                    SalesWeeklyPlanId = table.Column<int>(nullable: false),
                    PlannedDate = table.Column<DateTime>(nullable: false),
                    PlannedTime = table.Column<DateTime>(nullable: true),
                    SalesCompanyId = table.Column<int>(nullable: false),
                    VisitType = table.Column<string>(maxLength: 50, nullable: false),
                    IsCompleted = table.Column<bool>(nullable: false),
                    SalesVisitId = table.Column<int>(nullable: true),
                    Notes = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSalesWeeklyPlanItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppSalesWeeklyPlanItems_AppSalesCompanies_SalesCompanyId",
                        column: x => x.SalesCompanyId,
                        principalTable: "AppSalesCompanies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AppSalesWeeklyPlanItems_AppSalesVisits_SalesVisitId",
                        column: x => x.SalesVisitId,
                        principalTable: "AppSalesVisits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AppSalesWeeklyPlanItems_AppSalesWeeklyPlans_SalesWeeklyPlanId",
                        column: x => x.SalesWeeklyPlanId,
                        principalTable: "AppSalesWeeklyPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesAreas_TenantId",
                table: "AppSalesAreas",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesCompanies_SalesAreaId",
                table: "AppSalesCompanies",
                column: "SalesAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesCompanies_SalesCompanyTypeId",
                table: "AppSalesCompanies",
                column: "SalesCompanyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesCompanies_TenantId",
                table: "AppSalesCompanies",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesCompanyTypes_TenantId",
                table: "AppSalesCompanyTypes",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesServices_TenantId",
                table: "AppSalesServices",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesTargets_SalesTeamId",
                table: "AppSalesTargets",
                column: "SalesTeamId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesTargets_SalesUserId",
                table: "AppSalesTargets",
                column: "SalesUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesTargets_TenantId",
                table: "AppSalesTargets",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesTeams_ManagerId",
                table: "AppSalesTeams",
                column: "ManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesTeams_TenantId",
                table: "AppSalesTeams",
                column: "TenantId");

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

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesVisits_SalesCompanyId",
                table: "AppSalesVisits",
                column: "SalesCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesVisits_SalesUserId",
                table: "AppSalesVisits",
                column: "SalesUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesVisits_TenantId",
                table: "AppSalesVisits",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesVisitServices_SalesServiceId",
                table: "AppSalesVisitServices",
                column: "SalesServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesVisitServices_SalesVisitId",
                table: "AppSalesVisitServices",
                column: "SalesVisitId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesVisitServices_TenantId",
                table: "AppSalesVisitServices",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesWeeklyPlanItems_SalesCompanyId",
                table: "AppSalesWeeklyPlanItems",
                column: "SalesCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesWeeklyPlanItems_SalesVisitId",
                table: "AppSalesWeeklyPlanItems",
                column: "SalesVisitId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesWeeklyPlanItems_SalesWeeklyPlanId",
                table: "AppSalesWeeklyPlanItems",
                column: "SalesWeeklyPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesWeeklyPlanItems_TenantId",
                table: "AppSalesWeeklyPlanItems",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesWeeklyPlans_SalesUserId",
                table: "AppSalesWeeklyPlans",
                column: "SalesUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesWeeklyPlans_TenantId",
                table: "AppSalesWeeklyPlans",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppSalesTargets");

            migrationBuilder.DropTable(
                name: "AppSalesVisitServices");

            migrationBuilder.DropTable(
                name: "AppSalesWeeklyPlanItems");

            migrationBuilder.DropTable(
                name: "AppSalesServices");

            migrationBuilder.DropTable(
                name: "AppSalesVisits");

            migrationBuilder.DropTable(
                name: "AppSalesWeeklyPlans");

            migrationBuilder.DropTable(
                name: "AppSalesCompanies");

            migrationBuilder.DropTable(
                name: "AppSalesUsers");

            migrationBuilder.DropTable(
                name: "AppSalesAreas");

            migrationBuilder.DropTable(
                name: "AppSalesCompanyTypes");

            migrationBuilder.DropTable(
                name: "AppSalesTeams");
        }
    }
}
