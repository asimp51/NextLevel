using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class changeinProjectFiles : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "ProjectFiles");

            migrationBuilder.AlterColumn<byte[]>(
                name: "Bytes",
                table: "ProjectFiles",
                nullable: true,
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "ProjectFiles",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "ProjectFiles");

            migrationBuilder.AlterColumn<byte>(
                name: "Bytes",
                table: "ProjectFiles",
                type: "tinyint",
                nullable: true,
                oldClrType: typeof(byte[]),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "ProjectFiles",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
