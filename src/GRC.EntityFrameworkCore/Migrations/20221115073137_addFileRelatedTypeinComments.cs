using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addFileRelatedTypeinComments : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "ApplicationCommentses");

            migrationBuilder.AddColumn<byte[]>(
                name: "Bytes",
                table: "ApplicationCommentses",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "ApplicationCommentses",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                table: "ApplicationCommentses",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "ApplicationCommentses",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "FileSize",
                table: "ApplicationCommentses",
                nullable: false,
                defaultValue: 0L);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Bytes",
                table: "ApplicationCommentses");

            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "ApplicationCommentses");

            migrationBuilder.DropColumn(
                name: "FileExtension",
                table: "ApplicationCommentses");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "ApplicationCommentses");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "ApplicationCommentses");

            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "ApplicationCommentses",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
