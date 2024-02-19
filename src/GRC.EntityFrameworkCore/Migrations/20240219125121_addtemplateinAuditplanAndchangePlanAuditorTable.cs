using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addtemplateinAuditplanAndchangePlanAuditorTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "OrganizationName",
                table: "InternalAuditSchedules",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TemplateMRM",
                table: "InternalAuditPlans",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "InternalAuditPlanId",
                table: "InternalAuditPlanChecklists",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "InternalAuditScheduleId",
                table: "InternalAuditPlanChecklists",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "InternalAuditActivities",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TemplateMRM",
                table: "InternalAuditPlans");

            migrationBuilder.DropColumn(
                name: "InternalAuditScheduleId",
                table: "InternalAuditPlanChecklists");

            migrationBuilder.AlterColumn<string>(
                name: "OrganizationName",
                table: "InternalAuditSchedules",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "InternalAuditPlanId",
                table: "InternalAuditPlanChecklists",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "InternalAuditActivities",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);
        }
    }
}
