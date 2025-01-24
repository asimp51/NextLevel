using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addMeetingFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "ChairedBy",
                table: "ManagementReviews",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ConductedBy",
                table: "ManagementReviews",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChairedBy",
                table: "ManagementReviews");

            migrationBuilder.DropColumn(
                name: "ConductedBy",
                table: "ManagementReviews");
        }
    }
}
