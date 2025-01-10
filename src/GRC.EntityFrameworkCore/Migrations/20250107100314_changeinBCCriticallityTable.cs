using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class changeinBCCriticallityTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
          

            migrationBuilder.AddColumn<int>(
                name: "MTPDNumber",
                table: "BCCriticalities",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MTPDRange",
                table: "BCCriticalities",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MTPDSign",
                table: "BCCriticalities",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RRORange",
                table: "BCCriticalities",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RTONumber",
                table: "BCCriticalities",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RTOSign",
                table: "BCCriticalities",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
           ;

            migrationBuilder.DropColumn(
                name: "MTPDNumber",
                table: "BCCriticalities");

            migrationBuilder.DropColumn(
                name: "MTPDRange",
                table: "BCCriticalities");

            migrationBuilder.DropColumn(
                name: "MTPDSign",
                table: "BCCriticalities");

            migrationBuilder.DropColumn(
                name: "RRORange",
                table: "BCCriticalities");

            migrationBuilder.DropColumn(
                name: "RTONumber",
                table: "BCCriticalities");

            migrationBuilder.DropColumn(
                name: "RTOSign",
                table: "BCCriticalities");
        }
    }
}
