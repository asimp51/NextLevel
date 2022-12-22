using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class changeinProjectFileCommonforAllApp : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "ProjectFiles",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ModuleId",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RecordId",
                table: "ProjectFiles",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "ModuleId",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "RecordId",
                table: "ProjectFiles");
        }
    }
}
