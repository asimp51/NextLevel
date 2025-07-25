using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddERMTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ERMAssessments",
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
                    Title = table.Column<string>(nullable: false),
                    Team = table.Column<string>(nullable: true),
                    Immature = table.Column<int>(nullable: true),
                    Optimised = table.Column<int>(nullable: true),
                    Managed = table.Column<int>(nullable: true),
                    Performed = table.Column<int>(nullable: true),
                    Aware = table.Column<int>(nullable: true),
                    Notes = table.Column<string>(nullable: true),
                    OrganizationUnitId = table.Column<long>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ERMAssessments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ERMAssessments_AbpOrganizationUnits_OrganizationUnitId",
                        column: x => x.OrganizationUnitId,
                        principalTable: "AbpOrganizationUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ERMAssessments_OrganizationUnitId",
                table: "ERMAssessments",
                column: "OrganizationUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_ERMAssessments_TenantId",
                table: "ERMAssessments",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ERMAssessments");
        }
    }
}
