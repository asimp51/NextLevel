using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_IncidentInjury : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IncidentInjuries",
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
                    EmployeeName = table.Column<string>(nullable: true),
                    Sex = table.Column<int>(nullable: true),
                    Age = table.Column<int>(nullable: true),
                    Organizationname = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    UserId = table.Column<long>(nullable: true),
                    OrganizationUnitId = table.Column<long>(nullable: true),
                    LTDesignationId = table.Column<int>(nullable: true),
                    BodyPartId = table.Column<int>(nullable: true),
                    InjuryNatureId = table.Column<int>(nullable: true),
                    IncidentTreatmentId = table.Column<int>(nullable: true),
                    InjuryClassificationId = table.Column<int>(nullable: true),
                    IncidentId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncidentInjuries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IncidentInjuries_BodyParts_BodyPartId",
                        column: x => x.BodyPartId,
                        principalTable: "BodyParts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IncidentInjuries_Incidents_IncidentId",
                        column: x => x.IncidentId,
                        principalTable: "Incidents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IncidentInjuries_IncidentTreatments_IncidentTreatmentId",
                        column: x => x.IncidentTreatmentId,
                        principalTable: "IncidentTreatments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IncidentInjuries_InjuryClassifications_InjuryClassificationId",
                        column: x => x.InjuryClassificationId,
                        principalTable: "InjuryClassifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IncidentInjuries_InjuryNatures_InjuryNatureId",
                        column: x => x.InjuryNatureId,
                        principalTable: "InjuryNatures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IncidentInjuries_LTDesignations_LTDesignationId",
                        column: x => x.LTDesignationId,
                        principalTable: "LTDesignations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IncidentInjuries_AbpOrganizationUnits_OrganizationUnitId",
                        column: x => x.OrganizationUnitId,
                        principalTable: "AbpOrganizationUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IncidentInjuries_AbpUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IncidentInjuries_BodyPartId",
                table: "IncidentInjuries",
                column: "BodyPartId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentInjuries_IncidentId",
                table: "IncidentInjuries",
                column: "IncidentId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentInjuries_IncidentTreatmentId",
                table: "IncidentInjuries",
                column: "IncidentTreatmentId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentInjuries_InjuryClassificationId",
                table: "IncidentInjuries",
                column: "InjuryClassificationId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentInjuries_InjuryNatureId",
                table: "IncidentInjuries",
                column: "InjuryNatureId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentInjuries_LTDesignationId",
                table: "IncidentInjuries",
                column: "LTDesignationId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentInjuries_OrganizationUnitId",
                table: "IncidentInjuries",
                column: "OrganizationUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentInjuries_TenantId",
                table: "IncidentInjuries",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentInjuries_UserId",
                table: "IncidentInjuries",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IncidentInjuries");
        }
    }
}
