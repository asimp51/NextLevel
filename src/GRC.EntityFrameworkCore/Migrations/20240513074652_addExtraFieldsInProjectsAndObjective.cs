using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addExtraFieldsInProjectsAndObjective : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "ModuleId",
                table: "Todolists",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "MasterRecordId",
                table: "Todolists",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "MasterRecordId",
                table: "Projects",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ModuleId",
                table: "Projects",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BudgetAllocated",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BudgetAvailable",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BudgetForcast",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BudgetUtilized",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Currency",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrencyName",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsLinkedToObjective",
                table: "Objectives",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsLinkedToUN",
                table: "Objectives",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MasterRecordId",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "ModuleId",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "BudgetAllocated",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "BudgetAvailable",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "BudgetForcast",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "BudgetUtilized",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "Currency",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "CurrencyName",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "IsLinkedToObjective",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "IsLinkedToUN",
                table: "Objectives");

            migrationBuilder.AlterColumn<int>(
                name: "ModuleId",
                table: "Todolists",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "MasterRecordId",
                table: "Todolists",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);
        }
    }
}
