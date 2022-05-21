using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class changeRiskAndHazardTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "ApprovalId",
                table: "Risks",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IsDeparment",
                table: "Risks",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoOfControls",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "TaskAssigned",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Risks_ApprovalId",
                table: "Risks",
                column: "ApprovalId");

            migrationBuilder.AddForeignKey(
                name: "FK_Risks_AbpUsers_ApprovalId",
                table: "Risks",
                column: "ApprovalId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Risks_AbpUsers_ApprovalId",
                table: "Risks");

            migrationBuilder.DropIndex(
                name: "IX_Risks_ApprovalId",
                table: "Risks");

            migrationBuilder.DropColumn(
                name: "ApprovalId",
                table: "Risks");

            migrationBuilder.DropColumn(
                name: "IsDeparment",
                table: "Risks");

            migrationBuilder.DropColumn(
                name: "NoOfControls",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "TaskAssigned",
                table: "RiskHazards");
        }
    }
}
