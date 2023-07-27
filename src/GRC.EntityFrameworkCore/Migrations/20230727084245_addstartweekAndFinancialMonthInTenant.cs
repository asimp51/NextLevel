using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addstartweekAndFinancialMonthInTenant : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FinancialYearMonth",
                table: "AbpTenants",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Sex",
                table: "AbpTenants",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StartDayOfWeek",
                table: "AbpTenants",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FinancialYearMonth",
                table: "AbpTenants");

            migrationBuilder.DropColumn(
                name: "Sex",
                table: "AbpTenants");

            migrationBuilder.DropColumn(
                name: "StartDayOfWeek",
                table: "AbpTenants");
        }
    }
}
