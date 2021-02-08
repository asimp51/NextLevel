using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_InterestedPartyIssue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InterestedPartyIssues",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    CreationTime = table.Column<DateTime>(nullable: false),
                    CreatorUserId = table.Column<long>(nullable: true),
                    LastModificationTime = table.Column<DateTime>(nullable: true),
                    LastModifierUserId = table.Column<long>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeleterUserId = table.Column<long>(nullable: true),
                    DeletionTime = table.Column<DateTime>(nullable: true),
                    TenantId = table.Column<int>(nullable: true),
                    Needs = table.Column<string>(nullable: false),
                    Risk = table.Column<string>(nullable: true),
                    Opportunity = table.Column<string>(nullable: true),
                    InterestedPartyId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InterestedPartyIssues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InterestedPartyIssues_InterestedParties_InterestedPartyId",
                        column: x => x.InterestedPartyId,
                        principalTable: "InterestedParties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InterestedPartyIssues_InterestedPartyId",
                table: "InterestedPartyIssues",
                column: "InterestedPartyId");

            migrationBuilder.CreateIndex(
                name: "IX_InterestedPartyIssues_TenantId",
                table: "InterestedPartyIssues",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InterestedPartyIssues");
        }
    }
}
