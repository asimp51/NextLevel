using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_ManagementReview3367 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsCommunicated",
                table: "ManagementReviews",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Progress",
                table: "ManagementReviews",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ReminderTime",
                table: "ManagementReviews",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "ManagementReviews",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsCommunicated",
                table: "ManagementReviews");

            migrationBuilder.DropColumn(
                name: "Progress",
                table: "ManagementReviews");

            migrationBuilder.DropColumn(
                name: "ReminderTime",
                table: "ManagementReviews");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "ManagementReviews");
        }
    }
}
