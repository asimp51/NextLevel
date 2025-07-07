using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class RemoveTypeINKPI : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsCalculatedTarget",
                table: "KPIs");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IsCalculatedTarget",
                table: "KPIs",
                type: "int",
                nullable: true);
        }
    }
}
