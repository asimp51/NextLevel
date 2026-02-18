using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddFieldInSalesTeam : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SalesTeamId",
                table: "SalesWeeklyPlans",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SalesWeeklyPlans_SalesTeamId",
                table: "SalesWeeklyPlans",
                column: "SalesTeamId");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesWeeklyPlans_SalesTeams_SalesTeamId",
                table: "SalesWeeklyPlans",
                column: "SalesTeamId",
                principalTable: "SalesTeams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SalesWeeklyPlans_SalesTeams_SalesTeamId",
                table: "SalesWeeklyPlans");

            migrationBuilder.DropIndex(
                name: "IX_SalesWeeklyPlans_SalesTeamId",
                table: "SalesWeeklyPlans");

            migrationBuilder.DropColumn(
                name: "SalesTeamId",
                table: "SalesWeeklyPlans");
        }
    }
}
