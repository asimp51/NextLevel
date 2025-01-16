using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addFieldsinBIGeneral : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MBCO",
                table: "BIGenerals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MTPD",
                table: "BIGenerals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RTO",
                table: "BIGenerals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Rationale",
                table: "BIGenerals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WorsePossibleTimeOfDisruption",
                table: "BIGenerals",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MBCO",
                table: "BIGenerals");

            migrationBuilder.DropColumn(
                name: "MTPD",
                table: "BIGenerals");

            migrationBuilder.DropColumn(
                name: "RTO",
                table: "BIGenerals");

            migrationBuilder.DropColumn(
                name: "Rationale",
                table: "BIGenerals");

            migrationBuilder.DropColumn(
                name: "WorsePossibleTimeOfDisruption",
                table: "BIGenerals");
        }
    }
}
