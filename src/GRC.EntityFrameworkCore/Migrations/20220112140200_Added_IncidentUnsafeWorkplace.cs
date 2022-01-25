using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_IncidentUnsafeWorkplace : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IncidentUnsafeWorkplaces",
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
                    IncidentId = table.Column<int>(nullable: true),
                    IncidentUnsafeConditionId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncidentUnsafeWorkplaces", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IncidentUnsafeWorkplaces_Incidents_IncidentId",
                        column: x => x.IncidentId,
                        principalTable: "Incidents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IncidentUnsafeWorkplaces_IncidentUnsafeConditions_IncidentUnsafeConditionId",
                        column: x => x.IncidentUnsafeConditionId,
                        principalTable: "IncidentUnsafeConditions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IncidentUnsafeWorkplaces_IncidentId",
                table: "IncidentUnsafeWorkplaces",
                column: "IncidentId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentUnsafeWorkplaces_IncidentUnsafeConditionId",
                table: "IncidentUnsafeWorkplaces",
                column: "IncidentUnsafeConditionId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentUnsafeWorkplaces_TenantId",
                table: "IncidentUnsafeWorkplaces",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IncidentUnsafeWorkplaces");
        }
    }
}
