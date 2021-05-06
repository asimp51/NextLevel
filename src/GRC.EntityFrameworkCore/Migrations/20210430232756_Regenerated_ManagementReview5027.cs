using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_ManagementReview5027 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedDate",
                table: "ManagementReviews",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NotificationDate",
                table: "ManagementReviews",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompletedDate",
                table: "ManagementReviews");

            migrationBuilder.DropColumn(
                name: "NotificationDate",
                table: "ManagementReviews");
        }
    }
}
