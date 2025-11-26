using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class RedotheScoreInRHandAddNew : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "ResidualMatrixScore",
                table: "RiskHazards",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CurrentMatrixScore",
                table: "RiskHazards",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "BaseMatrixScore",
                table: "RiskHazards",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BaseMatrixScoreFormula",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentMatrixScoreFormula",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResidualMatrixScoreFormula",
                table: "RiskHazards",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BaseMatrixScoreFormula",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "CurrentMatrixScoreFormula",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "ResidualMatrixScoreFormula",
                table: "RiskHazards");

            migrationBuilder.AlterColumn<string>(
                name: "ResidualMatrixScore",
                table: "RiskHazards",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CurrentMatrixScore",
                table: "RiskHazards",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BaseMatrixScore",
                table: "RiskHazards",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldNullable: true);
        }
    }
}
