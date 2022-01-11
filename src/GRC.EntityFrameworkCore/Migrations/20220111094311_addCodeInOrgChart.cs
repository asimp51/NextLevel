using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addCodeInOrgChart : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "ParentId",
                table: "OrganizationalCharts",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "OrganizationalCharts",
                maxLength: 95,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationalCharts_ParentId",
                table: "OrganizationalCharts",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrganizationalCharts_OrganizationalCharts_ParentId",
                table: "OrganizationalCharts",
                column: "ParentId",
                principalTable: "OrganizationalCharts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrganizationalCharts_OrganizationalCharts_ParentId",
                table: "OrganizationalCharts");

            migrationBuilder.DropIndex(
                name: "IX_OrganizationalCharts_ParentId",
                table: "OrganizationalCharts");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "OrganizationalCharts");

            migrationBuilder.AlterColumn<long>(
                name: "ParentId",
                table: "OrganizationalCharts",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(int),
                oldNullable: true);
        }
    }
}
