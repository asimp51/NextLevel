using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_IncidentInjuryTreatment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IncidentInjuryTreatments",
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
                    IncidentInjuryId = table.Column<int>(nullable: true),
                    IncidentTreatmentId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncidentInjuryTreatments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IncidentInjuryTreatments_IncidentInjuries_IncidentInjuryId",
                        column: x => x.IncidentInjuryId,
                        principalTable: "IncidentInjuries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IncidentInjuryTreatments_IncidentTreatments_IncidentTreatmentId",
                        column: x => x.IncidentTreatmentId,
                        principalTable: "IncidentTreatments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IncidentInjuryTreatments_IncidentInjuryId",
                table: "IncidentInjuryTreatments",
                column: "IncidentInjuryId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentInjuryTreatments_IncidentTreatmentId",
                table: "IncidentInjuryTreatments",
                column: "IncidentTreatmentId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentInjuryTreatments_TenantId",
                table: "IncidentInjuryTreatments",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IncidentInjuryTreatments");
        }
    }
}
