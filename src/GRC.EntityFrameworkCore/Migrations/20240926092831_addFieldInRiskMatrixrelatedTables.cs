using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addFieldInRiskMatrixrelatedTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           

            migrationBuilder.AddColumn<int>(
                name: "Percentage",
                table: "Likelihoods",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MatrixValue",
                table: "LegendKeys",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Capital",
                table: "Consequences",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Currency",
                table: "Consequences",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrencyName",
                table: "Consequences",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Impact",
                table: "Consequences",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Max",
                table: "Consequences",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Min",
                table: "Consequences",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Percentage",
                table: "Likelihoods");

            migrationBuilder.DropColumn(
                name: "MatrixValue",
                table: "LegendKeys");

            migrationBuilder.DropColumn(
                name: "Capital",
                table: "Consequences");

            migrationBuilder.DropColumn(
                name: "Currency",
                table: "Consequences");

            migrationBuilder.DropColumn(
                name: "CurrencyName",
                table: "Consequences");

            migrationBuilder.DropColumn(
                name: "Impact",
                table: "Consequences");

            migrationBuilder.DropColumn(
                name: "Max",
                table: "Consequences");

            migrationBuilder.DropColumn(
                name: "Min",
                table: "Consequences");

           
        }
    }
}
