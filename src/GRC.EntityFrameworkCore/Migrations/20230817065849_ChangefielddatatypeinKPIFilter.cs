using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class ChangefielddatatypeinKPIFilter : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShowComulative",
                table: "KPIDashboardFilters");

            migrationBuilder.AddColumn<bool>(
                name: "ShowCumulative",
                table: "KPIDashboardFilters",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShowCumulative",
                table: "KPIDashboardFilters");

            migrationBuilder.AddColumn<string>(
                name: "ShowComulative",
                table: "KPIDashboardFilters",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
