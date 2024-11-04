using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addfieldsFiveYinIncident : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FiveId",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PersonalId",
                table: "IncidentResponces",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FiveId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "PersonalId",
                table: "IncidentResponces");
        }
    }
}
