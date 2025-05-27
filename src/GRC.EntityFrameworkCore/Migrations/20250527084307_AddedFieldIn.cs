using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddedFieldIn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Weightage",
                table: "Todolists",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Weightage",
                table: "Objectives",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Weightage",
                table: "Todolists");

            migrationBuilder.DropColumn(
                name: "Weightage",
                table: "Objectives");
        }
    }
}
