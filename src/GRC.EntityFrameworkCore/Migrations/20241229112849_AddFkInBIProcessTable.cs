using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddFkInBIProcessTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BIDepartmentId",
                table: "BIProcesses",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BIProcesses_BIDepartmentId",
                table: "BIProcesses",
                column: "BIDepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_BIProcesses_BIDepartments_BIDepartmentId",
                table: "BIProcesses",
                column: "BIDepartmentId",
                principalTable: "BIDepartments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BIProcesses_BIDepartments_BIDepartmentId",
                table: "BIProcesses");

            migrationBuilder.DropIndex(
                name: "IX_BIProcesses_BIDepartmentId",
                table: "BIProcesses");

            migrationBuilder.DropColumn(
                name: "BIDepartmentId",
                table: "BIProcesses");
        }
    }
}
