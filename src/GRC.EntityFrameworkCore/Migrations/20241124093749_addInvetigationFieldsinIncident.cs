using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addInvetigationFieldsinIncident : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PaperEvidence",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartEvidence",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PositionEvidence",
                table: "Incidents",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaperEvidence",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "PartEvidence",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "PositionEvidence",
                table: "Incidents");
        }
    }
}
