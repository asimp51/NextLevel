using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addNewFieldinTaskSubTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "TodoStatuses",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "TodoStatuses",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TodoStatuses",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "SerialNo",
                table: "TodoStatuses",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "TodoPriorities",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "CreatorUserId",
                table: "TodoPriorities",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "TodoPriorities",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "TodoPriorities",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TodoPriorities",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "TodoPriorities",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "TodoPriorities",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "TodoStatuses");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "TodoStatuses");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TodoStatuses");

            migrationBuilder.DropColumn(
                name: "SerialNo",
                table: "TodoStatuses");

            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "TodoPriorities");

            migrationBuilder.DropColumn(
                name: "CreatorUserId",
                table: "TodoPriorities");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "TodoPriorities");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "TodoPriorities");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TodoPriorities");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "TodoPriorities");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "TodoPriorities");
        }
    }
}
