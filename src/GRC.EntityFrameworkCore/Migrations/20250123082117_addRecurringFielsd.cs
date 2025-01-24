using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addRecurringFielsd : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NoOfDays",
                table: "ManagementReviews",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Range",
                table: "ManagementReviews",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Recurring",
                table: "ManagementReviews",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "RecurringDays",
                table: "ManagementReviews",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RecurringEndTime",
                table: "ManagementReviews",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RecurringStartTime",
                table: "ManagementReviews",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NoOfDays",
                table: "ManagementReviews");

            migrationBuilder.DropColumn(
                name: "Range",
                table: "ManagementReviews");

            migrationBuilder.DropColumn(
                name: "Recurring",
                table: "ManagementReviews");

            migrationBuilder.DropColumn(
                name: "RecurringDays",
                table: "ManagementReviews");

            migrationBuilder.DropColumn(
                name: "RecurringEndTime",
                table: "ManagementReviews");

            migrationBuilder.DropColumn(
                name: "RecurringStartTime",
                table: "ManagementReviews");
        }
    }
}
