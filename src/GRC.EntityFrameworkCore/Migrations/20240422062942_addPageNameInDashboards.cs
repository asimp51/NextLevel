using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addPageNameInDashboards : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PageName",
                table: "Dashboards",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PageName",
                table: "Dashboards");
        }
    }
}
