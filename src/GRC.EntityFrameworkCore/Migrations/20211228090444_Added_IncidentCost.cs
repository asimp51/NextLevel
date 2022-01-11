using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_IncidentCost : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IncidentCosts",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenantId = table.Column<int>(nullable: true),
                    WorkerRate = table.Column<decimal>(nullable: true),
                    SupervisorRate = table.Column<decimal>(nullable: true),
                    ManagerRate = table.Column<decimal>(nullable: true),
                    ExecutiveManagement = table.Column<decimal>(nullable: true),
                    CountryId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncidentCosts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IncidentCosts_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IncidentCosts_CountryId",
                table: "IncidentCosts",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentCosts_TenantId",
                table: "IncidentCosts",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IncidentCosts");
        }
    }
}
