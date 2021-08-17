using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_HazardResponsibility : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HazardResponsibilities",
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
                    table.PrimaryKey("PK_HazardResponsibilities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HazardResponsibilities_RiskHazards_RiskHazardId",
                        column: x => x.RiskHazardId,
                        principalTable: "RiskHazards",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HazardResponsibilities_AbpUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HazardResponsibilities_RiskHazardId",
                table: "HazardResponsibilities",
                column: "RiskHazardId");

            migrationBuilder.CreateIndex(
                name: "IX_HazardResponsibilities_TenantId",
                table: "HazardResponsibilities",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_HazardResponsibilities_UserId",
                table: "HazardResponsibilities",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HazardResponsibilities");
        }
    }
}
