using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_IncidentVehicleDamage : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IncidentVehicleDamages",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenantId = table.Column<int>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    PartId = table.Column<int>(nullable: false),
                    IncidentVehicleId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncidentVehicleDamages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IncidentVehicleDamages_IncidentVehicles_IncidentVehicleId",
                        column: x => x.IncidentVehicleId,
                        principalTable: "IncidentVehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IncidentVehicleDamages_IncidentVehicleId",
                table: "IncidentVehicleDamages",
                column: "IncidentVehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentVehicleDamages_TenantId",
                table: "IncidentVehicleDamages",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IncidentVehicleDamages");
        }
    }
}
