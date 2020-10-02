using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_InternalAuditActivity2668 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "InternalAuditActivities");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "InternalAuditActivities");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "InternalAuditActivities");

            migrationBuilder.AddColumn<DateTime>(
                name: "DayDate",
                table: "InternalAuditActivities",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "InternalAuditActivities",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_InternalAuditActivities_TenantId",
                table: "InternalAuditActivities",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InternalAuditActivities_TenantId",
                table: "InternalAuditActivities");

            migrationBuilder.DropColumn(
                name: "DayDate",
                table: "InternalAuditActivities");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "InternalAuditActivities");

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "InternalAuditActivities",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "InternalAuditActivities",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "InternalAuditActivities",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }
    }
}
