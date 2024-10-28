using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class HarmdataisinIncidenTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IncidentHarmData",
                table: "Incidents",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IncidentHarmData",
                table: "Incidents");
        }
    }
}
