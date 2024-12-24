using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addMinuteTableToAgenda : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AssignTask",
                table: "ManagementReviewAgendas",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                table: "ManagementReviewAgendas",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "ManagementReviewAgendas",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "ManagementReviewAgendas",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FileSize",
                table: "ManagementReviewAgendas",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "ManagementReviewAgendas",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignTask",
                table: "ManagementReviewAgendas");

            migrationBuilder.DropColumn(
                name: "FileExtension",
                table: "ManagementReviewAgendas");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "ManagementReviewAgendas");

            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "ManagementReviewAgendas");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "ManagementReviewAgendas");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "ManagementReviewAgendas");
        }
    }
}
