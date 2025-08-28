using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class changesInTblTeam : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "tblTeams",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ManagerId",
                table: "tblTeams",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RolesAndResponsilities",
                table: "tblTeams",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TeamMembers",
                table: "tblTeams",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblTeams_ManagerId",
                table: "tblTeams",
                column: "ManagerId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTeams_AbpUsers_ManagerId",
                table: "tblTeams",
                column: "ManagerId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTeams_AbpUsers_ManagerId",
                table: "tblTeams");

            migrationBuilder.DropIndex(
                name: "IX_tblTeams_ManagerId",
                table: "tblTeams");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "tblTeams");

            migrationBuilder.DropColumn(
                name: "ManagerId",
                table: "tblTeams");

            migrationBuilder.DropColumn(
                name: "RolesAndResponsilities",
                table: "tblTeams");

            migrationBuilder.DropColumn(
                name: "TeamMembers",
                table: "tblTeams");
        }
    }
}
