using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addNewMOCfieldinAuditPlan : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "InternalAuditPlans",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "CreatorUserId",
                table: "InternalAuditPlans",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "InternalAuditPlans",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "InternalAuditPlans",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "InternalAuditPlans",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "InternalAuditPlans",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "InternalAuditPlans",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "InternalAuditPlans",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "InternalAuditPlans");
        }
    }
}
