using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class changesinCARTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ActionVerfiedDescription",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActionVerfiedUsers",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CorrectionActionTakekBy",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CorrectionActionTakekByLastModifiedTime",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "CorrectiveActionImplementedBy",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CorrectiveActionImplementedUsers",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CorrectiveActionModifiedDate",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IsReviewAndVerfication",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReviewAndApprovedBy",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReviewAndApprovedDescription",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewAndApprovedLastModifiedTime",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewAndVerficationLastModifiedDate",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReviewAndVerficationUsers",
                table: "CorrectiveActions",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActionVerfiedDescription",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "ActionVerfiedUsers",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "CorrectionActionTakekBy",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "CorrectionActionTakekByLastModifiedTime",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "CorrectiveActionImplementedBy",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "CorrectiveActionImplementedUsers",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "CorrectiveActionModifiedDate",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "IsReviewAndVerfication",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "ReviewAndApprovedBy",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "ReviewAndApprovedDescription",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "ReviewAndApprovedLastModifiedTime",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "ReviewAndVerficationLastModifiedDate",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "ReviewAndVerficationUsers",
                table: "CorrectiveActions");
        }
    }
}
