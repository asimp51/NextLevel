using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddFientInInpectionJsonData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "JsonData",
                table: "Inspections",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JsonData",
                table: "Inspections");
        }
    }
}
