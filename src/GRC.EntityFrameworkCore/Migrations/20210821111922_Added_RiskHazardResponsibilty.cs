using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_RiskHazardResponsibilty : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "NextRiskDate",
                table: "Risks",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextRiskDate",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "RiskHazardResponsibilties",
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
                    RiskHazardId = table.Column<int>(nullable: true),
                    UserId = table.Column<long>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskHazardResponsibilties", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RiskHazardResponsibilties_RiskHazards_RiskHazardId",
                        column: x => x.RiskHazardId,
                        principalTable: "RiskHazards",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiskHazardResponsibilties_AbpUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RiskHazardResponsibilties_RiskHazardId",
                table: "RiskHazardResponsibilties",
                column: "RiskHazardId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskHazardResponsibilties_TenantId",
                table: "RiskHazardResponsibilties",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskHazardResponsibilties_UserId",
                table: "RiskHazardResponsibilties",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RiskHazardResponsibilties");

            migrationBuilder.DropColumn(
                name: "NextRiskDate",
                table: "Risks");

            migrationBuilder.DropColumn(
                name: "NextRiskDate",
                table: "RiskHazards");
        }
    }
}
