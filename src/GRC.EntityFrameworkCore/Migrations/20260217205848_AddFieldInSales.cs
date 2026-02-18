using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddFieldInSales : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsTeam",
                table: "SalesTeams",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "SalesAreaId",
                table: "SalesTeams",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WebAddress",
                table: "SalesCompanies",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                table: "SalesAreas",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SalesTeams_SalesAreaId",
                table: "SalesTeams",
                column: "SalesAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesAreas_CountryId",
                table: "SalesAreas",
                column: "CountryId");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesAreas_Countries_CountryId",
                table: "SalesAreas",
                column: "CountryId",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SalesTeams_SalesAreas_SalesAreaId",
                table: "SalesTeams",
                column: "SalesAreaId",
                principalTable: "SalesAreas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SalesAreas_Countries_CountryId",
                table: "SalesAreas");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesTeams_SalesAreas_SalesAreaId",
                table: "SalesTeams");

            migrationBuilder.DropIndex(
                name: "IX_SalesTeams_SalesAreaId",
                table: "SalesTeams");

            migrationBuilder.DropIndex(
                name: "IX_SalesAreas_CountryId",
                table: "SalesAreas");

            migrationBuilder.DropColumn(
                name: "IsTeam",
                table: "SalesTeams");

            migrationBuilder.DropColumn(
                name: "SalesAreaId",
                table: "SalesTeams");

            migrationBuilder.DropColumn(
                name: "WebAddress",
                table: "SalesCompanies");

            migrationBuilder.DropColumn(
                name: "CountryId",
                table: "SalesAreas");
        }
    }
}
