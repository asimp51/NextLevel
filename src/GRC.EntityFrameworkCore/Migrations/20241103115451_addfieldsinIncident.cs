using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addfieldsinIncident : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PersonalId",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PersonalId",
                table: "IncidentInjuries",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PersonalId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "PersonalId",
                table: "IncidentInjuries");
        }
    }
}
