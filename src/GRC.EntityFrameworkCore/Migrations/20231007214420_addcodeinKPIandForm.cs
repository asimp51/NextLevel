using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addcodeinKPIandForm : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "KPICode",
                table: "KPIs",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FBCode",
                table: "FormBuilders",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KPICode",
                table: "KPIs");

            migrationBuilder.DropColumn(
                name: "FBCode",
                table: "FormBuilders");
        }
    }
}
