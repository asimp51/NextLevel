using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addnewfieldsinHSEMainAndCategory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ReportingPeriodEnd",
                table: "HSEMains",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Favorite",
                table: "HSECategories",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Frequency",
                table: "HSECategories",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Goal",
                table: "HSECategories",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Impact",
                table: "HSECategories",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Reminder",
                table: "HSECategories",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReportingPeriodEnd",
                table: "HSEMains");

            migrationBuilder.DropColumn(
                name: "Favorite",
                table: "HSECategories");

            migrationBuilder.DropColumn(
                name: "Frequency",
                table: "HSECategories");

            migrationBuilder.DropColumn(
                name: "Goal",
                table: "HSECategories");

            migrationBuilder.DropColumn(
                name: "Impact",
                table: "HSECategories");

            migrationBuilder.DropColumn(
                name: "Reminder",
                table: "HSECategories");
        }
    }
}
