using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddNamefieldinKPIFilter : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "KPIDashboardFilters",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                table: "KPIDashboardFilters");
        }
    }
}
