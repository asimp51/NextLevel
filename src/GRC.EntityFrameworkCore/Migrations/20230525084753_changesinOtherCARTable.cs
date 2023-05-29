using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class changesinOtherCARTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StaffSelection",
                table: "CorrectiveActions");

            migrationBuilder.AddColumn<DateTime>(
                name: "RCALastModifeidDate",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "RCAUser",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RCAUsers",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReviewAndApproveUser",
                table: "CorrectiveActions",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RCALastModifeidDate",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "RCAUser",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "RCAUsers",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "ReviewAndApproveUser",
                table: "CorrectiveActions");

            migrationBuilder.AddColumn<int>(
                name: "StaffSelection",
                table: "CorrectiveActions",
                type: "int",
                nullable: true);
        }
    }
}
