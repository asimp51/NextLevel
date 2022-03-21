using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_LinkedCorporateObjective : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LinkedCorporateObjectives",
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
                    ObjectiveId = table.Column<int>(nullable: true),
                    CorporateObjectiveId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LinkedCorporateObjectives", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LinkedCorporateObjectives_CorporateObjectives_CorporateObjectiveId",
                        column: x => x.CorporateObjectiveId,
                        principalTable: "CorporateObjectives",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LinkedCorporateObjectives_Objectives_ObjectiveId",
                        column: x => x.ObjectiveId,
                        principalTable: "Objectives",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LinkedCorporateObjectives_CorporateObjectiveId",
                table: "LinkedCorporateObjectives",
                column: "CorporateObjectiveId");

            migrationBuilder.CreateIndex(
                name: "IX_LinkedCorporateObjectives_ObjectiveId",
                table: "LinkedCorporateObjectives",
                column: "ObjectiveId");

            migrationBuilder.CreateIndex(
                name: "IX_LinkedCorporateObjectives_TenantId",
                table: "LinkedCorporateObjectives",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LinkedCorporateObjectives");
        }
    }
}
