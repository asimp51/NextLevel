using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddPrioritizeforRTOandMTPDInBCCriticalities : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "MTPDPrioritize",
                table: "BCCriticalities",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RTOPrioritize",
                table: "BCCriticalities",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MTPDPrioritize",
                table: "BCCriticalities");

            migrationBuilder.DropColumn(
                name: "RTOPrioritize",
                table: "BCCriticalities");
        }
    }
}
