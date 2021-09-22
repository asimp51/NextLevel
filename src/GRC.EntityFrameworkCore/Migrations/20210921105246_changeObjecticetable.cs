using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class changeObjecticetable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Objectives_AbpOrganizationUnits_OrganizationUnitId",
                table: "Objectives");

            migrationBuilder.DropForeignKey(
                name: "FK_Objectives_AbpUsers_UserId",
                table: "Objectives");

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                table: "Objectives",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<long>(
                name: "OrganizationUnitId",
                table: "Objectives",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddForeignKey(
                name: "FK_Objectives_AbpOrganizationUnits_OrganizationUnitId",
                table: "Objectives",
                column: "OrganizationUnitId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Objectives_AbpUsers_UserId",
                table: "Objectives",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Objectives_AbpOrganizationUnits_OrganizationUnitId",
                table: "Objectives");

            migrationBuilder.DropForeignKey(
                name: "FK_Objectives_AbpUsers_UserId",
                table: "Objectives");

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                table: "Objectives",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "OrganizationUnitId",
                table: "Objectives",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Objectives_AbpOrganizationUnits_OrganizationUnitId",
                table: "Objectives",
                column: "OrganizationUnitId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Objectives_AbpUsers_UserId",
                table: "Objectives",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
