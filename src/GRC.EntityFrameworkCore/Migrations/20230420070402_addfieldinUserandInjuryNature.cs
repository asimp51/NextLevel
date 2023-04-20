using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addfieldinUserandInjuryNature : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Age",
                table: "IncidentInjuries");

            migrationBuilder.DropColumn(
                name: "Sex",
                table: "IncidentInjuries");

            migrationBuilder.AddColumn<int>(
                name: "IsInternal",
                table: "IncidentInjuries",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Age",
                table: "AbpUsers",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactMobileNo",
                table: "AbpUsers",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactOfficeNo",
                table: "AbpUsers",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Sex",
                table: "AbpUsers",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsInternal",
                table: "IncidentInjuries");

            migrationBuilder.DropColumn(
                name: "Age",
                table: "AbpUsers");

            migrationBuilder.DropColumn(
                name: "ContactMobileNo",
                table: "AbpUsers");

            migrationBuilder.DropColumn(
                name: "ContactOfficeNo",
                table: "AbpUsers");

            migrationBuilder.DropColumn(
                name: "Sex",
                table: "AbpUsers");

            migrationBuilder.AddColumn<int>(
                name: "Age",
                table: "IncidentInjuries",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Sex",
                table: "IncidentInjuries",
                type: "int",
                nullable: true);
        }
    }
}
