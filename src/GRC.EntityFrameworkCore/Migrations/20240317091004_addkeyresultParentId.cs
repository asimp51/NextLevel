using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addkeyresultParentId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ParentId",
                table: "KeyResults",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "KeyResults",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ParentId",
                table: "KeyResults");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "KeyResults");
        }
    }
}
