using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_ApplicationComments7156 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Coordinates",
                table: "ApplicationCommentses",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Latitude",
                table: "ApplicationCommentses",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Longitude",
                table: "ApplicationCommentses",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Coordinates",
                table: "ApplicationCommentses");

            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "ApplicationCommentses");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "ApplicationCommentses");
        }
    }
}
