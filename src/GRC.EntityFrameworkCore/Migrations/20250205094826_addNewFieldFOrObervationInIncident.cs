using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addNewFieldFOrObervationInIncident : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ObservationCommunicated",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ObservationCommunicatedTo",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ObservationCommunicatedUserId",
                table: "Incidents",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ObservationCommunicated",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "ObservationCommunicatedTo",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "ObservationCommunicatedUserId",
                table: "Incidents");
        }
    }
}
