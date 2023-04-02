using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_TypeOfChange6434 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "TypeOfChanges",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "CreatorUserId",
                table: "TypeOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "TypeOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "TypeOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TypeOfChanges",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "TypeOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "TypeOfChanges",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "TypeOfChanges");

            migrationBuilder.DropColumn(
                name: "CreatorUserId",
                table: "TypeOfChanges");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "TypeOfChanges");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "TypeOfChanges");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TypeOfChanges");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "TypeOfChanges");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "TypeOfChanges");
        }
    }
}
