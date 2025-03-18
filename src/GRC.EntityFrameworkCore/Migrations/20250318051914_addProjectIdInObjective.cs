using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addProjectIdInObjective : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProjectId",
                table: "Objectives",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Objectives_ProjectId",
                table: "Objectives",
                column: "ProjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_Objectives_ObjectiveLevels_ProjectId",
                table: "Objectives",
                column: "ProjectId",
                principalTable: "ObjectiveLevels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Objectives_ObjectiveLevels_ProjectId",
                table: "Objectives");

            migrationBuilder.DropIndex(
                name: "IX_Objectives_ProjectId",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "ProjectId",
                table: "Objectives");
        }
    }
}
