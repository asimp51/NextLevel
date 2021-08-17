using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_RiskHazard : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RiskHazards",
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
                    Description = table.Column<string>(nullable: true),
                    IsLegelConcern = table.Column<int>(nullable: true),
                    ExistingControls = table.Column<string>(nullable: true),
                    BaseRiskRatingName = table.Column<string>(nullable: true),
                    BaseRiskRatingColor = table.Column<string>(nullable: true),
                    BaseRiskMatrixToolId = table.Column<int>(nullable: true),
                    IsRiskAcceptable = table.Column<int>(nullable: true),
                    IsContigencyPlan = table.Column<int>(nullable: true),
                    FilePath = table.Column<string>(nullable: true),
                    ContigencyPlan = table.Column<string>(nullable: true),
                    ResidualRiskRatingName = table.Column<string>(nullable: true),
                    ResidualRiskRatingColor = table.Column<string>(nullable: true),
                    ResidualRiskMatrixToolId = table.Column<int>(nullable: true),
                    RiskImpactId = table.Column<int>(nullable: true),
                    RiskTypeId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskHazards", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RiskHazards_RiskImpacts_RiskImpactId",
                        column: x => x.RiskImpactId,
                        principalTable: "RiskImpacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiskHazards_RiskTypes_RiskTypeId",
                        column: x => x.RiskTypeId,
                        principalTable: "RiskTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RiskHazards_RiskImpactId",
                table: "RiskHazards",
                column: "RiskImpactId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskHazards_RiskTypeId",
                table: "RiskHazards",
                column: "RiskTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskHazards_TenantId",
                table: "RiskHazards",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RiskHazards");
        }
    }
}
