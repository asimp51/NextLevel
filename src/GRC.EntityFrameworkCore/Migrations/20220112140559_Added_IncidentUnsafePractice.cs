using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_IncidentUnsafePractice : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IncidentUnsafePractices",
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
                    IncidentUnsafePeopleId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncidentUnsafePractices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IncidentUnsafePractices_Incidents_IncidentId",
                        column: x => x.IncidentId,
                        principalTable: "Incidents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IncidentUnsafePractices_IncidentUnsafePeoples_IncidentUnsafePeopleId",
                        column: x => x.IncidentUnsafePeopleId,
                        principalTable: "IncidentUnsafePeoples",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IncidentUnsafePractices_IncidentId",
                table: "IncidentUnsafePractices",
                column: "IncidentId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentUnsafePractices_IncidentUnsafePeopleId",
                table: "IncidentUnsafePractices",
                column: "IncidentUnsafePeopleId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentUnsafePractices_TenantId",
                table: "IncidentUnsafePractices",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IncidentUnsafePractices");
        }
    }
}
