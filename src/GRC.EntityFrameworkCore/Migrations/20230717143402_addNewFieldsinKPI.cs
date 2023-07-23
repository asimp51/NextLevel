using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addNewFieldsinKPI : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Aggregated",
                table: "KPIs",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Direction",
                table: "KPIs",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Formula",
                table: "KPIs",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IsCalculatedTarget",
                table: "KPIs",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "KPICategoryId",
                table: "KPIs",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_KPIs_KPICategoryId",
                table: "KPIs",
                column: "KPICategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_KPIs_KPICategories_KPICategoryId",
                table: "KPIs",
                column: "KPICategoryId",
                principalTable: "KPICategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KPIs_KPICategories_KPICategoryId",
                table: "KPIs");

            migrationBuilder.DropIndex(
                name: "IX_KPIs_KPICategoryId",
                table: "KPIs");

            migrationBuilder.DropColumn(
                name: "Aggregated",
                table: "KPIs");

            migrationBuilder.DropColumn(
                name: "Direction",
                table: "KPIs");

            migrationBuilder.DropColumn(
                name: "Formula",
                table: "KPIs");

            migrationBuilder.DropColumn(
                name: "IsCalculatedTarget",
                table: "KPIs");

            migrationBuilder.DropColumn(
                name: "KPICategoryId",
                table: "KPIs");
        }
    }
}
