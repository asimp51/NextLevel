using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class changeInMOCtable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AprrovalDate",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "VerifiedById",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ManagementOfChanges_VerifiedById",
                table: "ManagementOfChanges",
                column: "VerifiedById");

            migrationBuilder.AddForeignKey(
                name: "FK_ManagementOfChanges_AbpUsers_VerifiedById",
                table: "ManagementOfChanges",
                column: "VerifiedById",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ManagementOfChanges_AbpUsers_VerifiedById",
                table: "ManagementOfChanges");

            migrationBuilder.DropIndex(
                name: "IX_ManagementOfChanges_VerifiedById",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "AprrovalDate",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "VerifiedById",
                table: "ManagementOfChanges");
        }
    }
}
