using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_SuggestedChange1198 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "SuggestedChanges",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "CreatorUserId",
                table: "SuggestedChanges",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "SuggestedChanges",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "SuggestedChanges",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IncidentId",
                table: "SuggestedChanges",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "SuggestedChanges",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "SuggestedChanges",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "SuggestedChanges",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SuggestedChanges_IncidentId",
                table: "SuggestedChanges",
                column: "IncidentId");

            migrationBuilder.AddForeignKey(
                name: "FK_SuggestedChanges_Incidents_IncidentId",
                table: "SuggestedChanges",
                column: "IncidentId",
                principalTable: "Incidents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SuggestedChanges_Incidents_IncidentId",
                table: "SuggestedChanges");

            migrationBuilder.DropIndex(
                name: "IX_SuggestedChanges_IncidentId",
                table: "SuggestedChanges");

            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "SuggestedChanges");

            migrationBuilder.DropColumn(
                name: "CreatorUserId",
                table: "SuggestedChanges");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "SuggestedChanges");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "SuggestedChanges");

            migrationBuilder.DropColumn(
                name: "IncidentId",
                table: "SuggestedChanges");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "SuggestedChanges");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "SuggestedChanges");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "SuggestedChanges");
        }
    }
}
