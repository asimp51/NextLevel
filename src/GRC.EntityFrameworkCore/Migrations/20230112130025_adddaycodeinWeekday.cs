using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class adddaycodeinWeekday : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DayCode",
                table: "Weekdays",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DayCode",
                table: "Weekdays");
        }
    }
}
