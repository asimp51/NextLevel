using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addTypeInTodolist : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Category",
                table: "Todolists",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "Todolists",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "Todolists");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Todolists");
        }
    }
}
