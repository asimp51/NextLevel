using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class changesInDependencyTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BIProcessId",
                table: "BCDependencies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Comments",
                table: "BCDependencies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Processes",
                table: "BCDependencies",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BCDependencies_BIProcessId",
                table: "BCDependencies",
                column: "BIProcessId");

            migrationBuilder.AddForeignKey(
                name: "FK_BCDependencies_BIProcesses_BIProcessId",
                table: "BCDependencies",
                column: "BIProcessId",
                principalTable: "BIProcesses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BCDependencies_BIProcesses_BIProcessId",
                table: "BCDependencies");

            migrationBuilder.DropIndex(
                name: "IX_BCDependencies_BIProcessId",
                table: "BCDependencies");

            migrationBuilder.DropColumn(
                name: "BIProcessId",
                table: "BCDependencies");

            migrationBuilder.DropColumn(
                name: "Comments",
                table: "BCDependencies");

            migrationBuilder.DropColumn(
                name: "Processes",
                table: "BCDependencies");
        }
    }
}
