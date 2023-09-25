using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addTableRiskAppetiteExample : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RiskTypeExamples",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenantId = table.Column<int>(nullable: true),
                    Example = table.Column<string>(nullable: true),
                    RiskTypeId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskTypeExamples", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RiskTypeExamples_RiskTypes_RiskTypeId",
                        column: x => x.RiskTypeId,
                        principalTable: "RiskTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RiskTypeExamples_RiskTypeId",
                table: "RiskTypeExamples",
                column: "RiskTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskTypeExamples_TenantId",
                table: "RiskTypeExamples",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RiskTypeExamples");
        }
    }
}
