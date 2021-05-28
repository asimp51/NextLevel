using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_Objective6225 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Objectives");

            migrationBuilder.AddColumn<string>(
                name: "Score",
                table: "Objectives",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Score",
                table: "Objectives");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Objectives",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
