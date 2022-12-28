using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addFileRelatedFieldinPFWTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "Bytes",
                table: "ProjectFileWorkflows",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "ProjectFileWorkflows",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                table: "ProjectFileWorkflows",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "ProjectFileWorkflows",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileSize",
                table: "ProjectFileWorkflows",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Bytes",
                table: "ProjectFileWorkflows");

            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "ProjectFileWorkflows");

            migrationBuilder.DropColumn(
                name: "FileExtension",
                table: "ProjectFileWorkflows");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "ProjectFileWorkflows");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "ProjectFileWorkflows");
        }
    }
}
