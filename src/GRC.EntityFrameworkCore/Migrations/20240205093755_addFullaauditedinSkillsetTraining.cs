using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addFullaauditedinSkillsetTraining : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "SkillSetTrainings",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "CreatorUserId",
                table: "SkillSetTrainings",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "SkillSetTrainings",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "SkillSetTrainings",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "SkillSetTrainings",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "SkillSetTrainings",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "SkillSetTrainings",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "MBytes",
                table: "SkillSetResults",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MContentType",
                table: "SkillSetResults",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MFileExtension",
                table: "SkillSetResults",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MFileName",
                table: "SkillSetResults",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "SBytes",
                table: "SkillSetResults",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SContentType",
                table: "SkillSetResults",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SFileExtension",
                table: "SkillSetResults",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SFileName",
                table: "SkillSetResults",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "SkillSetTrainings");

            migrationBuilder.DropColumn(
                name: "CreatorUserId",
                table: "SkillSetTrainings");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "SkillSetTrainings");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "SkillSetTrainings");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "SkillSetTrainings");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "SkillSetTrainings");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "SkillSetTrainings");

            migrationBuilder.DropColumn(
                name: "MBytes",
                table: "SkillSetResults");

            migrationBuilder.DropColumn(
                name: "MContentType",
                table: "SkillSetResults");

            migrationBuilder.DropColumn(
                name: "MFileExtension",
                table: "SkillSetResults");

            migrationBuilder.DropColumn(
                name: "MFileName",
                table: "SkillSetResults");

            migrationBuilder.DropColumn(
                name: "SBytes",
                table: "SkillSetResults");

            migrationBuilder.DropColumn(
                name: "SContentType",
                table: "SkillSetResults");

            migrationBuilder.DropColumn(
                name: "SFileExtension",
                table: "SkillSetResults");

            migrationBuilder.DropColumn(
                name: "SFileName",
                table: "SkillSetResults");
        }
    }
}
