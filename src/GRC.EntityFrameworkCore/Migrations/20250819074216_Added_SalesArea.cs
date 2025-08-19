using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_SalesArea : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppSalesTargets");

            migrationBuilder.DropTable(
                name: "AppSalesTeamMembers");

            migrationBuilder.DropTable(
                name: "AppSalesVisitServices");

            migrationBuilder.DropTable(
                name: "AppSalesWeeklyPlanItems");

            migrationBuilder.DropTable(
                name: "AppSalesTeams");

            migrationBuilder.DropTable(
                name: "AppSalesServices");

            migrationBuilder.DropTable(
                name: "AppSalesVisits");

            migrationBuilder.DropTable(
                name: "AppSalesWeeklyPlans");

            migrationBuilder.DropTable(
                name: "AppSalesCompanies");

            migrationBuilder.DropTable(
                name: "AppSalesCompanyTypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AppSalesAreas",
                table: "AppSalesAreas");

            migrationBuilder.RenameTable(
                name: "AppSalesAreas",
                newName: "SalesAreas");

            migrationBuilder.RenameIndex(
                name: "IX_AppSalesAreas_TenantId",
                table: "SalesAreas",
                newName: "IX_SalesAreas_TenantId");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "SalesAreas",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "SalesAreas",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_SalesAreas",
                table: "SalesAreas",
                column: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_SalesAreas",
                table: "SalesAreas");

            migrationBuilder.RenameTable(
                name: "SalesAreas",
                newName: "AppSalesAreas");

            migrationBuilder.RenameIndex(
                name: "IX_SalesAreas_TenantId",
                table: "AppSalesAreas",
                newName: "IX_AppSalesAreas_TenantId");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AppSalesAreas",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string));

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "AppSalesAreas",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_AppSalesAreas",
                table: "AppSalesAreas",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "AppSalesCompanyTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeleterUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TenantId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSalesCompanyTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppSalesServices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeleterUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TenantId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSalesServices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppSalesTeams",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeleterUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true),
                    ManagerId = table.Column<long>(type: "bigint", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TenantId = table.Column<int>(type: "int", nullable: true)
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
                name: "AppSalesWeeklyPlans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true),
                    DailyVisitTarget = table.Column<int>(type: "int", nullable: false),
                    DeleterUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true),
                    NewVisitRatio = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OptimizeRoute = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantId = table.Column<int>(type: "int", nullable: true),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    WeekEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    WeekStartDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSalesWeeklyPlans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppSalesWeeklyPlans_AbpUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AppSalesCompanies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ContactPerson = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeleterUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Designation = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    InterestLevel = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastVisitDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Latitude = table.Column<double>(type: "float", nullable: true),
                    Longitude = table.Column<double>(type: "float", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SalesAreaId = table.Column<int>(type: "int", nullable: true),
                    SalesCompanyTypeId = table.Column<int>(type: "int", nullable: true),
                    TenantId = table.Column<int>(type: "int", nullable: true)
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
                name: "AppSalesTargets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeleterUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true),
                    LeadAchieved = table.Column<int>(type: "int", nullable: false),
                    LeadTarget = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Period = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RevenueAchieved = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RevenueTarget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SalesTeamId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TargetType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantId = table.Column<int>(type: "int", nullable: true),
                    UserId = table.Column<long>(type: "bigint", nullable: true),
                    VisitAchieved = table.Column<int>(type: "int", nullable: false),
                    VisitTarget = table.Column<int>(type: "int", nullable: false)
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
                        name: "FK_AppSalesTargets_AbpUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AppSalesTeamMembers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeleterUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SalesTeamId = table.Column<int>(type: "int", nullable: false),
                    TenantId = table.Column<int>(type: "int", nullable: true),
                    UserId = table.Column<long>(type: "bigint", nullable: false)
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

            migrationBuilder.CreateTable(
                name: "AppSalesVisits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeleterUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Outcome = table.Column<int>(type: "int", nullable: false),
                    SalesCompanyId = table.Column<int>(type: "int", nullable: false),
                    TenantId = table.Column<int>(type: "int", nullable: true),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    VisitDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VisitType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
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
                        name: "FK_AppSalesVisits_AbpUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AppSalesVisitServices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeleterUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsDiscussed = table.Column<bool>(type: "bit", nullable: false),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SalesServiceId = table.Column<int>(type: "int", nullable: false),
                    SalesVisitId = table.Column<int>(type: "int", nullable: false),
                    TenantId = table.Column<int>(type: "int", nullable: true)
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
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeleterUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PlannedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PlannedTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SalesCompanyId = table.Column<int>(type: "int", nullable: false),
                    SalesVisitId = table.Column<int>(type: "int", nullable: true),
                    SalesWeeklyPlanId = table.Column<int>(type: "int", nullable: false),
                    TenantId = table.Column<int>(type: "int", nullable: true),
                    VisitType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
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
                name: "IX_AppSalesTargets_TenantId",
                table: "AppSalesTargets",
                column: "TenantId");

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

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesTeams_ManagerId",
                table: "AppSalesTeams",
                column: "ManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesTeams_TenantId",
                table: "AppSalesTeams",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesVisits_SalesCompanyId",
                table: "AppSalesVisits",
                column: "SalesCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesVisits_TenantId",
                table: "AppSalesVisits",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesVisits_UserId",
                table: "AppSalesVisits",
                column: "UserId");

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
                name: "IX_AppSalesWeeklyPlans_TenantId",
                table: "AppSalesWeeklyPlans",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSalesWeeklyPlans_UserId",
                table: "AppSalesWeeklyPlans",
                column: "UserId");
        }
    }
}
