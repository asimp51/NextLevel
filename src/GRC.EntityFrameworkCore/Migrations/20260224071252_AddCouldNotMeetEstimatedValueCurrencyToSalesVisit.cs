using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddCouldNotMeetEstimatedValueCurrencyToSalesVisit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CouldNotMeet",
                table: "SalesVisits",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Currency",
                table: "SalesVisits",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EstimatedValue",
                table: "SalesVisits",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CouldNotMeet",
                table: "SalesVisits");

            migrationBuilder.DropColumn(
                name: "Currency",
                table: "SalesVisits");

            migrationBuilder.DropColumn(
                name: "EstimatedValue",
                table: "SalesVisits");
        }
    }
}
