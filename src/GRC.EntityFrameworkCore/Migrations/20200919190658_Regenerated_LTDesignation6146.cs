using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_LTDesignation6146 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "LTDesignations",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "CreatorUserId",
                table: "LTDesignations",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "LTDesignations",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "LTDesignations",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "LTDesignations",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "LTDesignations",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "LTDesignations",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "LTDesignations");

            migrationBuilder.DropColumn(
                name: "CreatorUserId",
                table: "LTDesignations");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "LTDesignations");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "LTDesignations");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "LTDesignations");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "LTDesignations");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "LTDesignations");
        }
    }
}
