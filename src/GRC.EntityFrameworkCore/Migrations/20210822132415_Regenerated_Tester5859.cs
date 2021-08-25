using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_Tester5859 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "Testers");

            migrationBuilder.DropColumn(
                name: "CreatorUserId",
                table: "Testers");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "Testers");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "Testers");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Testers");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "Testers");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "Testers");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "Testers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "CreatorUserId",
                table: "Testers",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "Testers",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "Testers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Testers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "Testers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "Testers",
                type: "bigint",
                nullable: true);
        }
    }
}
