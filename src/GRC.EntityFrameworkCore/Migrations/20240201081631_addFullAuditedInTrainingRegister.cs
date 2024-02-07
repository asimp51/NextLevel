using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addFullAuditedInTrainingRegister : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "TrainingRegisters",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "CreatorUserId",
                table: "TrainingRegisters",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "TrainingRegisters",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "TrainingRegisters",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TrainingRegisters",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "TrainingRegisters",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "TrainingRegisters",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "CreatorUserId",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "TrainingRegisters");
        }
    }
}
