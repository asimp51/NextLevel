using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class removeaudittypefromcriteria : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LTAuditCriterias_LTAuditTypes_LTAuditTypeId",
                table: "LTAuditCriterias");

            migrationBuilder.DropIndex(
                name: "IX_LTAuditCriterias_LTAuditTypeId",
                table: "LTAuditCriterias");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_LTAuditCriterias_LTAuditTypeId",
                table: "LTAuditCriterias",
                column: "LTAuditTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_LTAuditCriterias_LTAuditTypes_LTAuditTypeId",
                table: "LTAuditCriterias",
                column: "LTAuditTypeId",
                principalTable: "LTAuditTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
