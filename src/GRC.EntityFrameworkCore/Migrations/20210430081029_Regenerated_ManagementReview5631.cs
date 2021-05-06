using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_ManagementReview5631 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MeetingDate",
                table: "ManagementReviews");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndTime",
                table: "ManagementReviews",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsCompleted",
                table: "ManagementReviews",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsNotify",
                table: "ManagementReviews",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "StartTime",
                table: "ManagementReviews",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndTime",
                table: "ManagementReviews");

            migrationBuilder.DropColumn(
                name: "IsCompleted",
                table: "ManagementReviews");

            migrationBuilder.DropColumn(
                name: "IsNotify",
                table: "ManagementReviews");

            migrationBuilder.DropColumn(
                name: "StartTime",
                table: "ManagementReviews");

            migrationBuilder.AddColumn<DateTime>(
                name: "MeetingDate",
                table: "ManagementReviews",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
