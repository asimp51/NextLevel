using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class changedataType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.AddColumn<decimal>(
                name: "Capital",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CapitalType",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Currency",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrencyName",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Impact",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Percentage",
                table: "Likelihoods",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Min",
                table: "Consequences",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Max",
                table: "Consequences",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Capital",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "CapitalType",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "Currency",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "CurrencyName",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "Impact",
                table: "RiskHazards");

            migrationBuilder.AlterColumn<int>(
                name: "Percentage",
                table: "Likelihoods",
                type: "int",
                nullable: true,
                oldClrType: typeof(decimal),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Min",
                table: "Consequences",
                type: "int",
                nullable: true,
                oldClrType: typeof(decimal),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Max",
                table: "Consequences",
                type: "int",
                nullable: true,
                oldClrType: typeof(decimal),
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Capital",
                table: "Consequences",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Currency",
                table: "Consequences",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrencyName",
                table: "Consequences",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Impact",
                table: "Consequences",
                type: "decimal(18,2)",
                nullable: true);
        }
    }
}
