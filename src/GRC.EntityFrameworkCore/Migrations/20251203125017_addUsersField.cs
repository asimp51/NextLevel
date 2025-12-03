using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addUsersField : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "Responsibility",
                table: "RiskMitigations",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "Responsibility",
                table: "RiskControls",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RiskMitigations_Responsibility",
                table: "RiskMitigations",
                column: "Responsibility");

            migrationBuilder.CreateIndex(
                name: "IX_RiskControls_Responsibility",
                table: "RiskControls",
                column: "Responsibility");

            migrationBuilder.AddForeignKey(
                name: "FK_RiskControls_AbpUsers_Responsibility",
                table: "RiskControls",
                column: "Responsibility",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskMitigations_AbpUsers_Responsibility",
                table: "RiskMitigations",
                column: "Responsibility",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RiskControls_AbpUsers_Responsibility",
                table: "RiskControls");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskMitigations_AbpUsers_Responsibility",
                table: "RiskMitigations");

            migrationBuilder.DropIndex(
                name: "IX_RiskMitigations_Responsibility",
                table: "RiskMitigations");

            migrationBuilder.DropIndex(
                name: "IX_RiskControls_Responsibility",
                table: "RiskControls");

            migrationBuilder.DropColumn(
                name: "Responsibility",
                table: "RiskMitigations");

            migrationBuilder.DropColumn(
                name: "Responsibility",
                table: "RiskControls");
        }
    }
}
