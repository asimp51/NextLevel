using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_AnalyticsTwelve6816 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AnalyticReportId",
                table: "AnalyticsTwelves",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticsTwelves_AnalyticReportId",
                table: "AnalyticsTwelves",
                column: "AnalyticReportId");

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyticsTwelves_AnalyticReports_AnalyticReportId",
                table: "AnalyticsTwelves",
                column: "AnalyticReportId",
                principalTable: "AnalyticReports",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnalyticsTwelves_AnalyticReports_AnalyticReportId",
                table: "AnalyticsTwelves");

            migrationBuilder.DropIndex(
                name: "IX_AnalyticsTwelves_AnalyticReportId",
                table: "AnalyticsTwelves");

            migrationBuilder.DropColumn(
                name: "AnalyticReportId",
                table: "AnalyticsTwelves");
        }
    }
}
