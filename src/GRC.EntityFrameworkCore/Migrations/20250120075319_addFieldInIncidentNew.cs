using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addFieldInIncidentNew : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Comment",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Conclusion",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BodyPartName",
                table: "IncidentInjuries",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Comment",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "Conclusion",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "BodyPartName",
                table: "IncidentInjuries");
        }
    }
}
