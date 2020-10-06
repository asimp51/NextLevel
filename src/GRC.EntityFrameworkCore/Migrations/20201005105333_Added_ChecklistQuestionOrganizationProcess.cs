using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_ChecklistQuestionOrganizationProcess : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChecklistQuestionOrganizationProcesses",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    TenantId = table.Column<int>(nullable: true),
                    ChecklistQuestionId = table.Column<int>(nullable: false),
                    OrganizationProcessId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChecklistQuestionOrganizationProcesses", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChecklistQuestionOrganizationProcesses_TenantId",
                table: "ChecklistQuestionOrganizationProcesses",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChecklistQuestionOrganizationProcesses");
        }
    }
}
