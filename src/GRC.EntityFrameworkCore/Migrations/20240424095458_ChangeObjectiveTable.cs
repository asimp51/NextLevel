using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class ChangeObjectiveTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "AssignedTo",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "Objectives",
                maxLength: 95,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Duration",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LookAhead",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ParentId",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ResultType",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResultTypeName",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StartValue",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TargetValue",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "Objectives",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Values",
                table: "AbpTenants",
                maxLength: 65536,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Objectives_AssignedTo",
                table: "Objectives",
                column: "AssignedTo");

            migrationBuilder.CreateIndex(
                name: "IX_Objectives_ParentId",
                table: "Objectives",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Objectives_AbpUsers_AssignedTo",
                table: "Objectives",
                column: "AssignedTo",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Objectives_Objectives_ParentId",
                table: "Objectives",
                column: "ParentId",
                principalTable: "Objectives",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Objectives_AbpUsers_AssignedTo",
                table: "Objectives");

            migrationBuilder.DropForeignKey(
                name: "FK_Objectives_Objectives_ParentId",
                table: "Objectives");

            migrationBuilder.DropIndex(
                name: "IX_Objectives_AssignedTo",
                table: "Objectives");

            migrationBuilder.DropIndex(
                name: "IX_Objectives_ParentId",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "AssignedTo",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "DueDate",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "Duration",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "LookAhead",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "ParentId",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "ResultType",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "ResultTypeName",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "StartValue",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "TargetValue",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "Values",
                table: "AbpTenants");
        }
    }
}
