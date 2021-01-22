using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_TblHSEEmergencyImpactMagnitude : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblHSEEmergencyImpactMagnitudes",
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
                    EmergencyImpactMagnitudeName = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblHSEEmergencyImpactMagnitudes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblHSEEmergencyProbableConsequences",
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
                    EmergencyProbableConsequenceName = table.Column<string>(maxLength: 500, nullable: false),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblHSEEmergencyProbableConsequences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblHSEEmergencyProbableOccurrences",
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
                    EmergencyProbableOccurrenceName = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblHSEEmergencyProbableOccurrences", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblHSEEmergencyImpactMagnitudes_TenantId",
                table: "tblHSEEmergencyImpactMagnitudes",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_tblHSEEmergencyProbableConsequences_TenantId",
                table: "tblHSEEmergencyProbableConsequences",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_tblHSEEmergencyProbableOccurrences_TenantId",
                table: "tblHSEEmergencyProbableOccurrences",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblHSEEmergencyImpactMagnitudes");

            migrationBuilder.DropTable(
                name: "tblHSEEmergencyProbableConsequences");

            migrationBuilder.DropTable(
                name: "tblHSEEmergencyProbableOccurrences");
        }
    }
}
