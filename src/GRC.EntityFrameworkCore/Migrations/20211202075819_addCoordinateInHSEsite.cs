using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addCoordinateInHSEsite : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Latitude",
                table: "HSESites",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Longitude",
                table: "HSESites",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "HSESites");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "HSESites");
        }
    }
}
