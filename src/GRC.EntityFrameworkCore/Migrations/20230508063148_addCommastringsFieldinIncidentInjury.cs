using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addCommastringsFieldinIncidentInjury : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BodyPartData",
                table: "IncidentInjuries",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IncidentTreatmentData",
                table: "IncidentInjuries",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InjuryNatureData",
                table: "IncidentInjuries",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BodyPartData",
                table: "IncidentInjuries");

            migrationBuilder.DropColumn(
                name: "IncidentTreatmentData",
                table: "IncidentInjuries");

            migrationBuilder.DropColumn(
                name: "InjuryNatureData",
                table: "IncidentInjuries");
        }
    }
}
