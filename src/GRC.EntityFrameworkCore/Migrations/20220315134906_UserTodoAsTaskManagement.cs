using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class UserTodoAsTaskManagement : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Priority",
                table: "Todolists",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Priority",
                table: "Todolists");
        }
    }
}
