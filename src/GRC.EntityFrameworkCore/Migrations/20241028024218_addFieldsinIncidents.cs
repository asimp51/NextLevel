using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addFieldsinIncidents : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IncidentPreventionDescription",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsRepeated",
                table: "Incidents",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IncidentPreventionDescription",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "IsRepeated",
                table: "Incidents");
        }
    }
}
