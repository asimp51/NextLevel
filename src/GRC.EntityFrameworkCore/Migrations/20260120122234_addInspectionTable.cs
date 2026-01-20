using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addInspectionTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Inspections",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenantId = table.Column<int>(nullable: true),
                    Title = table.Column<string>(nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    Purpose = table.Column<string>(nullable: true),
                    Status = table.Column<int>(nullable: true),
                    ChecklistId = table.Column<int>(nullable: true),
                    Shift = table.Column<string>(nullable: true),
                    ExternalUser = table.Column<string>(nullable: true),
                    FilePath = table.Column<string>(nullable: true),
                    FileExtension = table.Column<string>(nullable: true),
                    InternalUser = table.Column<string>(nullable: true),
                    FileName = table.Column<string>(nullable: true),
                    FileSize = table.Column<int>(nullable: true),
                    OrganizationUnitId = table.Column<long>(nullable: true),
                    InspectionTypeId = table.Column<int>(nullable: true),
                    InspectionLocationId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inspections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Inspections_InspectionLocations_InspectionLocationId",
                        column: x => x.InspectionLocationId,
                        principalTable: "InspectionLocations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Inspections_InpectionTypes_InspectionTypeId",
                        column: x => x.InspectionTypeId,
                        principalTable: "InpectionTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Inspections_AbpOrganizationUnits_OrganizationUnitId",
                        column: x => x.OrganizationUnitId,
                        principalTable: "AbpOrganizationUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Inspections_InspectionLocationId",
                table: "Inspections",
                column: "InspectionLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Inspections_InspectionTypeId",
                table: "Inspections",
                column: "InspectionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Inspections_OrganizationUnitId",
                table: "Inspections",
                column: "OrganizationUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Inspections_TenantId",
                table: "Inspections",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Inspections");
        }
    }
}
