using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addResulotionfieldinProjectFiles : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Resolution",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ResolutionStatus",
                table: "ProjectFiles",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Resolution",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "ResolutionStatus",
                table: "ProjectFiles");
        }
    }
}
