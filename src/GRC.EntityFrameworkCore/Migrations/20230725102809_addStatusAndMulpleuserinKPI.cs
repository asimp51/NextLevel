using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addStatusAndMulpleuserinKPI : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssignedTos",
                table: "KPIs",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "KPIs",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignedTos",
                table: "KPIs");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "KPIs");
        }
    }
}
