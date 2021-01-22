using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_TblQMSProductCategory1260 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "tblQMSProductCategories",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "CreatorUserId",
                table: "tblQMSProductCategories",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "tblQMSProductCategories",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "tblQMSProductCategories",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "tblQMSProductCategories",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "tblQMSProductCategories",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "tblQMSProductCategories",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "tblQMSProductCategories");

            migrationBuilder.DropColumn(
                name: "CreatorUserId",
                table: "tblQMSProductCategories");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "tblQMSProductCategories");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "tblQMSProductCategories");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "tblQMSProductCategories");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "tblQMSProductCategories");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "tblQMSProductCategories");
        }
    }
}
