using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addfieldinKPIandKPIFilter : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserList",
                table: "KPIs",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DashboardGuid",
                table: "KPIDashboardFilters",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserList",
                table: "KPIs");

            migrationBuilder.DropColumn(
                name: "DashboardGuid",
                table: "KPIDashboardFilters");
        }
    }
}
