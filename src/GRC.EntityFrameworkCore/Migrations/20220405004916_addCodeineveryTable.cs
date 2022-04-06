using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addCodeineveryTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RiskCode",
                table: "Risks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ObjectiveCode",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MRMCode",
                table: "ManagementReviews",
                nullable: true);

            //migrationBuilder.AddColumn<DateTime>(
            //    name: "DueDate",
            //    table: "KeyResults",
            //    nullable: true);

            //migrationBuilder.AddColumn<decimal>(
            //    name: "Progress",
            //    table: "KeyResults",
            //    nullable: true);

            //migrationBuilder.AddColumn<int>(
            //    name: "Status",
            //    table: "KeyResults",
            //    nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IncidentCode",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProjectCode",
                table: "ImprovementProjects",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HSECode",
                table: "HSEMains",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CARCode",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CalibrationCode",
                table: "Calibrations",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RiskCode",
                table: "Risks");

            migrationBuilder.DropColumn(
                name: "ObjectiveCode",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "MRMCode",
                table: "ManagementReviews");

            //migrationBuilder.DropColumn(
            //    name: "DueDate",
            //    table: "KeyResults");

            //migrationBuilder.DropColumn(
            //    name: "Progress",
            //    table: "KeyResults");

            //migrationBuilder.DropColumn(
            //    name: "Status",
            //    table: "KeyResults");

            migrationBuilder.DropColumn(
                name: "IncidentCode",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "ProjectCode",
                table: "ImprovementProjects");

            migrationBuilder.DropColumn(
                name: "HSECode",
                table: "HSEMains");

            migrationBuilder.DropColumn(
                name: "CARCode",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "CalibrationCode",
                table: "Calibrations");
        }
    }
}
