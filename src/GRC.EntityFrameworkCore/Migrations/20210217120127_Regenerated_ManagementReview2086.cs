using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_ManagementReview2086 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
            //    name: "Department",
            //    table: "ManagementReviews");

            //migrationBuilder.DropColumn(
            //    name: "MeetingType",
            //    table: "ManagementReviews");

            migrationBuilder.AddColumn<long>(
                name: "DepartmentId",
                table: "ManagementReviews",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MeetingTypeId",
                table: "ManagementReviews",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MonitoringFrequencyId",
                table: "ManagementReviews",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ManagementReviews_DepartmentId",
                table: "ManagementReviews",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ManagementReviews_MeetingTypeId",
                table: "ManagementReviews",
                column: "MeetingTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ManagementReviews_MonitoringFrequencyId",
                table: "ManagementReviews",
                column: "MonitoringFrequencyId");

            migrationBuilder.AddForeignKey(
                name: "FK_ManagementReviews_AbpOrganizationUnits_DepartmentId",
                table: "ManagementReviews",
                column: "DepartmentId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ManagementReviews_LTMeetingTypes_MeetingTypeId",
                table: "ManagementReviews",
                column: "MeetingTypeId",
                principalTable: "LTMeetingTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ManagementReviews_LTMonitoringFrequencies_MonitoringFrequenc~",
                table: "ManagementReviews",
                column: "MonitoringFrequencyId",
                principalTable: "LTMonitoringFrequencies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ManagementReviews_AbpOrganizationUnits_DepartmentId",
                table: "ManagementReviews");

            migrationBuilder.DropForeignKey(
                name: "FK_ManagementReviews_LTMeetingTypes_MeetingTypeId",
                table: "ManagementReviews");

            migrationBuilder.DropForeignKey(
                name: "FK_ManagementReviews_LTMonitoringFrequencies_MonitoringFrequenc~",
                table: "ManagementReviews");

            migrationBuilder.DropIndex(
                name: "IX_ManagementReviews_DepartmentId",
                table: "ManagementReviews");

            migrationBuilder.DropIndex(
                name: "IX_ManagementReviews_MeetingTypeId",
                table: "ManagementReviews");

            migrationBuilder.DropIndex(
                name: "IX_ManagementReviews_MonitoringFrequencyId",
                table: "ManagementReviews");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "ManagementReviews");

            migrationBuilder.DropColumn(
                name: "MeetingTypeId",
                table: "ManagementReviews");

            migrationBuilder.DropColumn(
                name: "MonitoringFrequencyId",
                table: "ManagementReviews");

            //migrationBuilder.AddColumn<long>(
            //    name: "Department",
            //    table: "ManagementReviews",
            //    type: "bigint",
            //    nullable: false,
            //    defaultValue: 0L);

            //migrationBuilder.AddColumn<int>(
            //    name: "MeetingType",
            //    table: "ManagementReviews",
            //    type: "int",
            //    nullable: false,
            //    defaultValue: 0);
        }
    }
}
