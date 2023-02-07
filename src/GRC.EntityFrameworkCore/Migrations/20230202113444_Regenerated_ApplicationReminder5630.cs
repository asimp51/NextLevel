using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_ApplicationReminder5630 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "ApplicationReminders",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "ApplicationReminders");
        }
    }
}
