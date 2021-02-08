using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_Incident3542 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IncidentDescription",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IncidentName",
                table: "Incidents",
                nullable: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IncidentDescription",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "IncidentName",
                table: "Incidents");
        }
    }
}
