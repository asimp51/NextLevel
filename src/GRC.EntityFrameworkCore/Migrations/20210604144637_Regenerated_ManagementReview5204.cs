using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_ManagementReview5204 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ManagementReviews_LTMonitoringFrequencies_MonitoringFrequenc~",
                table: "ManagementReviews");

            migrationBuilder.DropIndex(
                name: "IX_ManagementReviews_MonitoringFrequencyId",
                table: "ManagementReviews");

            migrationBuilder.DropColumn(
                name: "MonitoringFrequencyId",
                table: "ManagementReviews");

            migrationBuilder.AddColumn<int>(
                name: "LTMonitoringFrequencyId",
                table: "ManagementReviews",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ManagementReviews_LTMonitoringFrequencyId",
                table: "ManagementReviews",
                column: "LTMonitoringFrequencyId");

            migrationBuilder.AddForeignKey(
                name: "FK_ManagementReviews_LTMonitoringFrequencies_LTMonitoringFreque~",
                table: "ManagementReviews",
                column: "LTMonitoringFrequencyId",
                principalTable: "LTMonitoringFrequencies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ManagementReviews_LTMonitoringFrequencies_LTMonitoringFreque~",
                table: "ManagementReviews");

            migrationBuilder.DropIndex(
                name: "IX_ManagementReviews_LTMonitoringFrequencyId",
                table: "ManagementReviews");

            migrationBuilder.DropColumn(
                name: "LTMonitoringFrequencyId",
                table: "ManagementReviews");

            migrationBuilder.AddColumn<int>(
                name: "MonitoringFrequencyId",
                table: "ManagementReviews",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ManagementReviews_MonitoringFrequencyId",
                table: "ManagementReviews",
                column: "MonitoringFrequencyId");

            migrationBuilder.AddForeignKey(
                name: "FK_ManagementReviews_LTMonitoringFrequencies_MonitoringFrequenc~",
                table: "ManagementReviews",
                column: "MonitoringFrequencyId",
                principalTable: "LTMonitoringFrequencies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
