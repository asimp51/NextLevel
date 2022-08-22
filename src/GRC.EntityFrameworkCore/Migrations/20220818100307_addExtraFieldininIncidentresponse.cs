using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addExtraFieldininIncidentresponse : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                table: "IncidentResponces",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "IncidentResponces",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "IncidentResponces",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FileSize",
                table: "IncidentResponces",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IncidentCrisisTeamId",
                table: "IncidentResponces",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IncidentResponseTeamId",
                table: "IncidentResponces",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileExtension",
                table: "IncidentResponces");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "IncidentResponces");

            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "IncidentResponces");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "IncidentResponces");

            migrationBuilder.DropColumn(
                name: "IncidentCrisisTeamId",
                table: "IncidentResponces");

            migrationBuilder.DropColumn(
                name: "IncidentResponseTeamId",
                table: "IncidentResponces");
        }
    }
}
