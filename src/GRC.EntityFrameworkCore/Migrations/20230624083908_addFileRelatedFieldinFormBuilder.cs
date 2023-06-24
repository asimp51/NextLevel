using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addFileRelatedFieldinFormBuilder : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "Bytes",
                table: "FormBuilders",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "FormBuilders",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                table: "FormBuilders",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "FormBuilders",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "FileSize",
                table: "FormBuilders",
                nullable: false,
                defaultValue: 0L);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Bytes",
                table: "FormBuilders");

            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "FormBuilders");

            migrationBuilder.DropColumn(
                name: "FileExtension",
                table: "FormBuilders");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "FormBuilders");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "FormBuilders");
        }
    }
}
