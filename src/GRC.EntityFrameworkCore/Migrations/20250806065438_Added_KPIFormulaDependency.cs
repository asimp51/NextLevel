using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_KPIFormulaDependency : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KPIFormulaDependencies",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenantId = table.Column<int>(nullable: true),
                    ParentKPIId = table.Column<int>(nullable: true),
                    DependentKPIId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KPIFormulaDependencies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KPIFormulaDependencies_KPIs_DependentKPIId",
                        column: x => x.DependentKPIId,
                        principalTable: "KPIs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_KPIFormulaDependencies_KPIs_ParentKPIId",
                        column: x => x.ParentKPIId,
                        principalTable: "KPIs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_KPIFormulaDependencies_DependentKPIId",
                table: "KPIFormulaDependencies",
                column: "DependentKPIId");

            migrationBuilder.CreateIndex(
                name: "IX_KPIFormulaDependencies_ParentKPIId",
                table: "KPIFormulaDependencies",
                column: "ParentKPIId");

            migrationBuilder.CreateIndex(
                name: "IX_KPIFormulaDependencies_TenantId",
                table: "KPIFormulaDependencies",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KPIFormulaDependencies");
        }
    }
}
