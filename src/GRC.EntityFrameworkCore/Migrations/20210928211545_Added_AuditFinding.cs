using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_AuditFinding : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuditFindings",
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
                    Standard = table.Column<string>(nullable: true),
                    Requirement = table.Column<string>(nullable: true),
                    Finding = table.Column<string>(nullable: true),
                    Evidence = table.Column<string>(nullable: true),
                    FilePath = table.Column<string>(nullable: true),
                    Classification = table.Column<int>(nullable: true),
                    ChecklistQuestionId = table.Column<int>(nullable: true),
                    InternalAuditScheduleId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditFindings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditFindings_ChecklistQuestions_ChecklistQuestionId",
                        column: x => x.ChecklistQuestionId,
                        principalTable: "ChecklistQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AuditFindings_InternalAuditSchedules_InternalAuditScheduleId",
                        column: x => x.InternalAuditScheduleId,
                        principalTable: "InternalAuditSchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditFindings_ChecklistQuestionId",
                table: "AuditFindings",
                column: "ChecklistQuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditFindings_InternalAuditScheduleId",
                table: "AuditFindings",
                column: "InternalAuditScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditFindings_TenantId",
                table: "AuditFindings",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditFindings");
        }
    }
}
