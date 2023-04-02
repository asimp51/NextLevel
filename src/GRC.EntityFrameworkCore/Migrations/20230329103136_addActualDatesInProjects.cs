using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addActualDatesInProjects : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "BaselineEndDate",
                table: "Projects",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "BaselineStartDate",
                table: "Projects",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActualBaselineEndDate",
                table: "Projects",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsActualBaselineStartDate",
                table: "Projects",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsManual",
                table: "Projects",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Work",
                table: "Projects",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BaselineEndDate",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "BaselineStartDate",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "IsActualBaselineEndDate",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "IsActualBaselineStartDate",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "IsManual",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "Work",
                table: "Projects");
        }
    }
}
