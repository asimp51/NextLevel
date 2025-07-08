using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class ChangeTypeINKPI : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsCalculatedTarget",
                table: "KPIs",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsCalculatedTarget",
                table: "KPIs");
        }
    }
}
