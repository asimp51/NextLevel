using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddFieldsinProjectFiles : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DocumentNo",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsLock",
                table: "ProjectFiles",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OCRLanguage",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RetentionDate",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RetentionMoveTo",
                table: "ProjectFiles",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "RetentionType",
                table: "ProjectFiles",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Tags",
                table: "ProjectFiles",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DocumentNo",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "DueDate",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "IsLock",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "OCRLanguage",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "RetentionDate",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "RetentionMoveTo",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "RetentionType",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "Tags",
                table: "ProjectFiles");
        }
    }
}
