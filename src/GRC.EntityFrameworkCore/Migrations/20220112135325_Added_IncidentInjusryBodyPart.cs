using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_IncidentInjusryBodyPart : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IncidentInjusryBodyParts",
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
                    BodyPartId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncidentInjusryBodyParts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IncidentInjusryBodyParts_BodyParts_BodyPartId",
                        column: x => x.BodyPartId,
                        principalTable: "BodyParts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IncidentInjusryBodyParts_IncidentInjuries_IncidentInjuryId",
                        column: x => x.IncidentInjuryId,
                        principalTable: "IncidentInjuries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IncidentInjusryBodyParts_BodyPartId",
                table: "IncidentInjusryBodyParts",
                column: "BodyPartId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentInjusryBodyParts_IncidentInjuryId",
                table: "IncidentInjusryBodyParts",
                column: "IncidentInjuryId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentInjusryBodyParts_TenantId",
                table: "IncidentInjusryBodyParts",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IncidentInjusryBodyParts");
        }
    }
}
