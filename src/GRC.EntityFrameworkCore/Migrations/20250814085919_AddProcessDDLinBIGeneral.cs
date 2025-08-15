using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddProcessDDLinBIGeneral : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DNProcesses",
                table: "BIGenerals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpProcesses",
                table: "BIGenerals",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DNProcesses",
                table: "BIGenerals");

            migrationBuilder.DropColumn(
                name: "UpProcesses",
                table: "BIGenerals");
        }
    }
}
