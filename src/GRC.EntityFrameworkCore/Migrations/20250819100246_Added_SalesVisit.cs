using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_SalesVisit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SalesVisits",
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
                    VisitDate = table.Column<DateTime>(nullable: true),
                    VisitType = table.Column<int>(nullable: true),
                    Outcome = table.Column<int>(nullable: true),
                    Notes = table.Column<string>(nullable: true),
                    UserId = table.Column<long>(nullable: true),
                    SalesCompanyId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesVisits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalesVisits_SalesCompanies_SalesCompanyId",
                        column: x => x.SalesCompanyId,
                        principalTable: "SalesCompanies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesVisits_AbpUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SalesVisits_SalesCompanyId",
                table: "SalesVisits",
                column: "SalesCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesVisits_TenantId",
                table: "SalesVisits",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesVisits_UserId",
                table: "SalesVisits",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SalesVisits");
        }
    }
}
