using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class changeTypeNullIntrainingReg : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "Expiry",
                table: "TrainingRegisters",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<byte[]>(
                name: "MBytes",
                table: "TrainingRegisters",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MContentType",
                table: "TrainingRegisters",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MFileExtension",
                table: "TrainingRegisters",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MFileName",
                table: "TrainingRegisters",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "SBytes",
                table: "TrainingRegisters",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SContentType",
                table: "TrainingRegisters",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SFileExtension",
                table: "TrainingRegisters",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SFileName",
                table: "TrainingRegisters",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MBytes",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "MContentType",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "MFileExtension",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "MFileName",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "SBytes",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "SContentType",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "SFileExtension",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "SFileName",
                table: "TrainingRegisters");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Expiry",
                table: "TrainingRegisters",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldNullable: true);
        }
    }
}
