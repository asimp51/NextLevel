using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addFkCriteriainAuditfinding : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_AuditFindings_Standard",
                table: "AuditFindings",
                column: "Standard");

            migrationBuilder.AddForeignKey(
                name: "FK_AuditFindings_LTAuditCriterias_Standard",
                table: "AuditFindings",
                column: "Standard",
                principalTable: "LTAuditCriterias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AuditFindings_LTAuditCriterias_Standard",
                table: "AuditFindings");

            migrationBuilder.DropIndex(
                name: "IX_AuditFindings_Standard",
                table: "AuditFindings");
        }
    }
}
