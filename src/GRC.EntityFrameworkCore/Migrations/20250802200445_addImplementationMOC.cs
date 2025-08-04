using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addImplementationMOC : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ActualClosingDate",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualImplementationStartDate",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovalNotes",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FlowType",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "InitiationDate",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InitiatorDepartment",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InitiatorName",
                table: "ManagementOfChanges",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActualClosingDate",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "ActualImplementationStartDate",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "ApprovalNotes",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "FlowType",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "InitiationDate",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "InitiatorDepartment",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "InitiatorName",
                table: "ManagementOfChanges");
        }
    }
}
