using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class UpdateRemoveTenantFromTableAuditPlan : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "InternalAuditPlans");

            migrationBuilder.DropColumn(
                name: "CreatorUserId",
                table: "InternalAuditPlans");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "InternalAuditPlans");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "InternalAuditPlans");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "InternalAuditPlans");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "InternalAuditPlans");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "InternalAuditPlans");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "InternalAuditPlans",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "CreatorUserId",
                table: "InternalAuditPlans",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "InternalAuditPlans",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "InternalAuditPlans",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "InternalAuditPlans",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "InternalAuditPlans",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "InternalAuditPlans",
                type: "bigint",
                nullable: true);
        }
    }
}
