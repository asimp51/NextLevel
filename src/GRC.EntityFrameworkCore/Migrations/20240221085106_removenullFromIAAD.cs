using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class removenullFromIAAD : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InternalAuditActivityDepartments_InternalAuditActivities_InternalAuditActivityId",
                table: "InternalAuditActivityDepartments");

            migrationBuilder.AlterColumn<int>(
                name: "InternalAuditActivityId",
                table: "InternalAuditActivityDepartments",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_InternalAuditActivityDepartments_InternalAuditActivities_InternalAuditActivityId",
                table: "InternalAuditActivityDepartments",
                column: "InternalAuditActivityId",
                principalTable: "InternalAuditActivities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InternalAuditActivityDepartments_InternalAuditActivities_InternalAuditActivityId",
                table: "InternalAuditActivityDepartments");

            migrationBuilder.AlterColumn<int>(
                name: "InternalAuditActivityId",
                table: "InternalAuditActivityDepartments",
                type: "int",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AddForeignKey(
                name: "FK_InternalAuditActivityDepartments_InternalAuditActivities_InternalAuditActivityId",
                table: "InternalAuditActivityDepartments",
                column: "InternalAuditActivityId",
                principalTable: "InternalAuditActivities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
