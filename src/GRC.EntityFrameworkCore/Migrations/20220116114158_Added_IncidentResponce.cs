using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_IncidentResponce : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IncidentResponces",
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
                    Reportable = table.Column<int>(nullable: true),
                    ExternalOrganization = table.Column<string>(nullable: true),
                    WhoNoified = table.Column<int>(nullable: true),
                    NotifiedDate = table.Column<DateTime>(nullable: true),
                    PriorIncident = table.Column<int>(nullable: true),
                    IncidentCondition = table.Column<int>(nullable: true),
                    IncidentRisk = table.Column<int>(nullable: true),
                    DirectCause = table.Column<int>(nullable: true),
                    RCA = table.Column<int>(nullable: true),
                    RCADescription = table.Column<string>(nullable: true),
                    LWD = table.Column<int>(nullable: true),
                    IncidentCostId = table.Column<int>(nullable: true),
                    InvestigationRequired = table.Column<int>(nullable: true),
                    TargetDate = table.Column<DateTime>(nullable: true),
                    AssignedToId = table.Column<long>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncidentResponces", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IncidentResponces_AbpUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IncidentResponces_AssignedToId",
                table: "IncidentResponces",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentResponces_TenantId",
                table: "IncidentResponces",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IncidentResponces");
        }
    }
}
