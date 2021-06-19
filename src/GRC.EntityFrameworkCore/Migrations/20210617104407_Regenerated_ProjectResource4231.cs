using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_ProjectResource4231 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "ProjectResources",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "ProjectResources");
        }
    }
}
