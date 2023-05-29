using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class ImplementationfieldCARTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ActionVerfiedDate",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActionVerfiedLastModifiedDate",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewAndApprovedDate",
                table: "CorrectiveActions",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActionVerfiedDate",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "ActionVerfiedLastModifiedDate",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "ReviewAndApprovedDate",
                table: "CorrectiveActions");
        }
    }
}
