using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addJsonDatainRM : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "LegendKeys");

            migrationBuilder.AddColumn<string>(
                name: "JsonData",
                table: "RiskMatrixes",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Max",
                table: "LegendKeys",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JsonData",
                table: "RiskMatrixes");

            migrationBuilder.AlterColumn<int>(
                name: "Max",
                table: "LegendKeys",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "LegendKeys",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
