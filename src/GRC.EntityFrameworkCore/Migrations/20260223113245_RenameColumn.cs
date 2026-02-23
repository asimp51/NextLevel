using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class RenameColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WeekEndDate",
                table: "SalesWeeklyPlans");

            migrationBuilder.DropColumn(
                name: "WeekStartDate",
                table: "SalesWeeklyPlans");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "SalesWeeklyPlans",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "SalesWeeklyPlans",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsUnplanned",
                table: "SalesWeeklyPlanItems",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "SalesWeeklyPlans");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "SalesWeeklyPlans");

            migrationBuilder.DropColumn(
                name: "IsUnplanned",
                table: "SalesWeeklyPlanItems");

            migrationBuilder.AddColumn<DateTime>(
                name: "WeekEndDate",
                table: "SalesWeeklyPlans",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "WeekStartDate",
                table: "SalesWeeklyPlans",
                type: "datetime2",
                nullable: true);
        }
    }
}
