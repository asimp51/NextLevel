using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_SalesVisitService : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SalesVisitServices",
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
                    IsDiscussed = table.Column<bool>(nullable: false),
                    Notes = table.Column<string>(nullable: true),
                    SalesVisitId = table.Column<int>(nullable: true),
                    SalesServiceId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesVisitServices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalesVisitServices_SalesServices_SalesServiceId",
                        column: x => x.SalesServiceId,
                        principalTable: "SalesServices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesVisitServices_SalesVisits_SalesVisitId",
                        column: x => x.SalesVisitId,
                        principalTable: "SalesVisits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SalesVisitServices_SalesServiceId",
                table: "SalesVisitServices",
                column: "SalesServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesVisitServices_SalesVisitId",
                table: "SalesVisitServices",
                column: "SalesVisitId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesVisitServices_TenantId",
                table: "SalesVisitServices",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SalesVisitServices");
        }
    }
}
