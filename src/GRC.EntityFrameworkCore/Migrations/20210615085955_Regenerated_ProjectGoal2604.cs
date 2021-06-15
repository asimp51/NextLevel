using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_ProjectGoal2604 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GoalId",
                table: "ProjectGoals",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProjectGoals_GoalId",
                table: "ProjectGoals",
                column: "GoalId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectGoals_Goals_GoalId",
                table: "ProjectGoals",
                column: "GoalId",
                principalTable: "Goals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProjectGoals_Goals_GoalId",
                table: "ProjectGoals");

            migrationBuilder.DropIndex(
                name: "IX_ProjectGoals_GoalId",
                table: "ProjectGoals");

            migrationBuilder.DropColumn(
                name: "GoalId",
                table: "ProjectGoals");
        }
    }
}
