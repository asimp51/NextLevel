using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_InternalAuditActivityAuditTeam : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InternalAuditActivityAuditTeams",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    TenantId = table.Column<int>(nullable: true),
                    InternalAuditActivityId = table.Column<int>(nullable: false),
                    AuditTeamId = table.Column<long>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InternalAuditActivityAuditTeams", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InternalAuditActivityAuditTeams_TenantId",
                table: "InternalAuditActivityAuditTeams",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InternalAuditActivityAuditTeams");
        }
    }
}
