using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_IncidentOtherCost : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IncidentOtherCosts",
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
                    Cost = table.Column<decimal>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    IncidentCostHeadId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncidentOtherCosts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IncidentOtherCosts_IncidentCostHeads_IncidentCostHeadId",
                        column: x => x.IncidentCostHeadId,
                        principalTable: "IncidentCostHeads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IncidentOtherCosts_IncidentCostHeadId",
                table: "IncidentOtherCosts",
                column: "IncidentCostHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentOtherCosts_TenantId",
                table: "IncidentOtherCosts",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IncidentOtherCosts");
        }
    }
}
