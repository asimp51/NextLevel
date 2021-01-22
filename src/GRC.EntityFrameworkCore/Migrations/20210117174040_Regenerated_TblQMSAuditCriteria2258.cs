using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_TblQMSAuditCriteria2258 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblQMSAuditCriterias",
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
                    AuditCriteriaName = table.Column<string>(maxLength: 50, nullable: true),
                    AuditTypeId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblQMSAuditCriterias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblQMSAuditCriterias_LTAuditTypes_AuditTypeId",
                        column: x => x.AuditTypeId,
                        principalTable: "LTAuditTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblQMSAuditCriterias_AuditTypeId",
                table: "tblQMSAuditCriterias",
                column: "AuditTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_tblQMSAuditCriterias_TenantId",
                table: "tblQMSAuditCriterias",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblQMSAuditCriterias");
        }
    }
}
