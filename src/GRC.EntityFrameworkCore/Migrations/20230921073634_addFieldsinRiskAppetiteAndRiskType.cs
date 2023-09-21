using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addFieldsinRiskAppetiteAndRiskType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ActivationDate",
                table: "RiskTypes",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "RiskTypes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPublish",
                table: "RiskTypes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "PublishDate",
                table: "RiskTypes",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActivationDate",
                table: "RiskAppetites",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "RiskAppetites",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPublish",
                table: "RiskAppetites",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "PublishDate",
                table: "RiskAppetites",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActivationDate",
                table: "RiskTypes");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "RiskTypes");

            migrationBuilder.DropColumn(
                name: "IsPublish",
                table: "RiskTypes");

            migrationBuilder.DropColumn(
                name: "PublishDate",
                table: "RiskTypes");

            migrationBuilder.DropColumn(
                name: "ActivationDate",
                table: "RiskAppetites");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "RiskAppetites");

            migrationBuilder.DropColumn(
                name: "IsPublish",
                table: "RiskAppetites");

            migrationBuilder.DropColumn(
                name: "PublishDate",
                table: "RiskAppetites");
        }
    }
}
