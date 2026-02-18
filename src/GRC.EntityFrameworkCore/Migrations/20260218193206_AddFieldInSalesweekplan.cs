using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddFieldInSalesweekplan : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FilterContext",
                table: "SalesWeeklyPlans",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PlanName",
                table: "SalesWeeklyPlans",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FilterContext",
                table: "SalesWeeklyPlans");

            migrationBuilder.DropColumn(
                name: "PlanName",
                table: "SalesWeeklyPlans");
        }
    }
}
