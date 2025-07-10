using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddFieldsinTodolist : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Practicality",
                table: "Todolists",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Purpose",
                table: "Todolists",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Usability",
                table: "Todolists",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Practicality",
                table: "Todolists");

            migrationBuilder.DropColumn(
                name: "Purpose",
                table: "Todolists");

            migrationBuilder.DropColumn(
                name: "Usability",
                table: "Todolists");
        }
    }
}
