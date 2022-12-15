using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addfulleditedMRMAgenda : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "ManagementReviewAgendas",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "CreatorUserId",
                table: "ManagementReviewAgendas",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "ManagementReviewAgendas",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "ManagementReviewAgendas",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ManagementReviewAgendas",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "ManagementReviewAgendas",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "ManagementReviewAgendas",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "ManagementReviewAgendas");

            migrationBuilder.DropColumn(
                name: "CreatorUserId",
                table: "ManagementReviewAgendas");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "ManagementReviewAgendas");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "ManagementReviewAgendas");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ManagementReviewAgendas");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "ManagementReviewAgendas");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "ManagementReviewAgendas");
        }
    }
}
