using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addimplementationInCAR : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ChangesCommunicated",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ImplementationModifiedDate",
                table: "CorrectiveActions",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChangesCommunicated",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "ImplementationModifiedDate",
                table: "CorrectiveActions");
        }
    }
}
