using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addResponsibilityFieldInKPI : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "AssignedTo",
                table: "KPIs",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_KPIs_AssignedTo",
                table: "KPIs",
                column: "AssignedTo");

            migrationBuilder.AddForeignKey(
                name: "FK_KPIs_AbpUsers_AssignedTo",
                table: "KPIs",
                column: "AssignedTo",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KPIs_AbpUsers_AssignedTo",
                table: "KPIs");

            migrationBuilder.DropIndex(
                name: "IX_KPIs_AssignedTo",
                table: "KPIs");

            migrationBuilder.DropColumn(
                name: "AssignedTo",
                table: "KPIs");
        }
    }
}
