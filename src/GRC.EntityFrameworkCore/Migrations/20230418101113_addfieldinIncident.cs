using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addfieldinIncident : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "InvestigationDate",
                table: "Incidents",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReportedDate",
                table: "Incidents",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InvestigationDate",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "ReportedDate",
                table: "Incidents");
        }
    }
}
