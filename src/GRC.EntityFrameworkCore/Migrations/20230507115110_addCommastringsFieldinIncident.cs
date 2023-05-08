using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addCommastringsFieldinIncident : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IncidentCollaborationData",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreventionData",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnsafePracticeData",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnsafeWorkplaceData",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "FileSize",
                table: "IncidentFiles",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<byte[]>(
                name: "Bytes",
                table: "IncidentFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "IncidentFiles",
                nullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "FileSize",
                table: "CorrectiveActionFiles",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Bytes",
                table: "CorrectiveActionFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "CorrectiveActionFiles",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IncidentCollaborationData",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "PreventionData",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "UnsafePracticeData",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "UnsafeWorkplaceData",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "Bytes",
                table: "IncidentFiles");

            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "IncidentFiles");

            migrationBuilder.DropColumn(
                name: "Bytes",
                table: "CorrectiveActionFiles");

            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "CorrectiveActionFiles");

            migrationBuilder.AlterColumn<decimal>(
                name: "FileSize",
                table: "IncidentFiles",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(long));

            migrationBuilder.AlterColumn<int>(
                name: "FileSize",
                table: "CorrectiveActionFiles",
                type: "int",
                nullable: true,
                oldClrType: typeof(long),
                oldNullable: true);
        }
    }
}
