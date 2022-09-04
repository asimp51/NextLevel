using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addFieldsinHazard : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "RiskOwner",
                table: "RiskHazards",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RiskHazards_RiskOwner",
                table: "RiskHazards",
                column: "RiskOwner");

            migrationBuilder.AddForeignKey(
                name: "FK_RiskHazards_AbpUsers_RiskOwner",
                table: "RiskHazards",
                column: "RiskOwner",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RiskHazards_AbpUsers_RiskOwner",
                table: "RiskHazards");

            migrationBuilder.DropIndex(
                name: "IX_RiskHazards_RiskOwner",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "DueDate",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "RiskOwner",
                table: "RiskHazards");
        }
    }
}
