using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_Objective8408 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TeamId",
                table: "Objectives",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Objectives_TeamId",
                table: "Objectives",
                column: "TeamId");

            migrationBuilder.AddForeignKey(
                name: "FK_Objectives_tblTeams_TeamId",
                table: "Objectives",
                column: "TeamId",
                principalTable: "tblTeams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Objectives_tblTeams_TeamId",
                table: "Objectives");

            migrationBuilder.DropIndex(
                name: "IX_Objectives_TeamId",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "Objectives");
        }
    }
}
