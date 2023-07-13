using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_KPIEntry7702 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KPIEntries_KPIs_KPIId",
                table: "KPIEntries");

            migrationBuilder.AlterColumn<int>(
                name: "KPIId",
                table: "KPIEntries",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_KPIEntries_KPIs_KPIId",
                table: "KPIEntries",
                column: "KPIId",
                principalTable: "KPIs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KPIEntries_KPIs_KPIId",
                table: "KPIEntries");

            migrationBuilder.AlterColumn<int>(
                name: "KPIId",
                table: "KPIEntries",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_KPIEntries_KPIs_KPIId",
                table: "KPIEntries",
                column: "KPIId",
                principalTable: "KPIs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
