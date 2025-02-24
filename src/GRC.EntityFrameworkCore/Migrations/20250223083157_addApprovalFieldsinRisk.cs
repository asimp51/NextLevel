using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addApprovalFieldsinRisk : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovalDate",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovalHistory",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovalStatus",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApproverId",
                table: "RiskHazards",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApprovalDate",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "ApprovalHistory",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "ApprovalStatus",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "ApproverId",
                table: "RiskHazards");
        }
    }
}
