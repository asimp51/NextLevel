using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class RemoveTaskCode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TaskCode",
                table: "Todolists");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TaskCode",
                table: "Todolists",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
