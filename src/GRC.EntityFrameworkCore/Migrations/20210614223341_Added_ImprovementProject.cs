using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_ImprovementProject : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ImprovementProjects",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    CreationTime = table.Column<DateTime>(nullable: false),
                    CreatorUserId = table.Column<long>(nullable: true),
                    LastModificationTime = table.Column<DateTime>(nullable: true),
                    LastModifierUserId = table.Column<long>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeleterUserId = table.Column<long>(nullable: true),
                    DeletionTime = table.Column<DateTime>(nullable: true),
                    TenantId = table.Column<int>(nullable: true),
                    Title = table.Column<string>(nullable: false),
                    FilePath = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    Status = table.Column<int>(nullable: true),
                    Priority = table.Column<int>(nullable: true),
                    Budget = table.Column<decimal>(nullable: true),
                    StartDate = table.Column<DateTime>(nullable: true),
                    EndDate = table.Column<DateTime>(nullable: true),
                    TeamId = table.Column<int>(nullable: true),
                    ProjectManagerId = table.Column<long>(nullable: true),
                    ProjectApproverId = table.Column<long>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImprovementProjects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ImprovementProjects_AbpUsers_ProjectApproverId",
                        column: x => x.ProjectApproverId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ImprovementProjects_AbpUsers_ProjectManagerId",
                        column: x => x.ProjectManagerId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ImprovementProjects_tblTeams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "tblTeams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ImprovementProjects_ProjectApproverId",
                table: "ImprovementProjects",
                column: "ProjectApproverId");

            migrationBuilder.CreateIndex(
                name: "IX_ImprovementProjects_ProjectManagerId",
                table: "ImprovementProjects",
                column: "ProjectManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_ImprovementProjects_TeamId",
                table: "ImprovementProjects",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_ImprovementProjects_TenantId",
                table: "ImprovementProjects",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ImprovementProjects");
        }
    }
}
