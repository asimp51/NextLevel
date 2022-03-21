using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_KeyResult : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CorrectiveActions_NCSources_NCSourceId",
                table: "CorrectiveActions");

            migrationBuilder.DropForeignKey(
                name: "FK_KeyResults_Objectives_ObjectiveId",
                table: "KeyResults");

            migrationBuilder.DropForeignKey(
                name: "FK_KeyResults_AbpUsers_UserId",
                table: "KeyResults");

            migrationBuilder.DropIndex(
                name: "IX_KeyResults_UserId",
                table: "KeyResults");

            migrationBuilder.DropIndex(
                name: "IX_CorrectiveActions_NCSourceId",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "TaskId",
                table: "Todolists");

            migrationBuilder.DropColumn(
                name: "DueDate",
                table: "KeyResults");

            migrationBuilder.DropColumn(
                name: "Progress",
                table: "KeyResults");

            migrationBuilder.DropColumn(
                name: "Score",
                table: "KeyResults");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "KeyResults");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "KeyResults");

            migrationBuilder.AlterColumn<int>(
                name: "Progress",
                table: "Todolists",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Color",
                table: "Todolists",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                table: "Todolists",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "Todolists",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "Todolists",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FileSize",
                table: "Todolists",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MasterRecordId",
                table: "Todolists",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ModuleId",
                table: "Todolists",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Todolists",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "KeyResults",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "ResultType",
                table: "KeyResults",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ObjectiveId",
                table: "KeyResults",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<long>(
                name: "AssignedTo",
                table: "KeyResults",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "KeyResults",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "KeyResults",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "KeyResults",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_KeyResults_AssignedTo",
                table: "KeyResults",
                column: "AssignedTo");

            migrationBuilder.AddForeignKey(
                name: "FK_KeyResults_AbpUsers_AssignedTo",
                table: "KeyResults",
                column: "AssignedTo",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_KeyResults_Objectives_ObjectiveId",
                table: "KeyResults",
                column: "ObjectiveId",
                principalTable: "Objectives",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KeyResults_AbpUsers_AssignedTo",
                table: "KeyResults");

            migrationBuilder.DropForeignKey(
                name: "FK_KeyResults_Objectives_ObjectiveId",
                table: "KeyResults");

            migrationBuilder.DropIndex(
                name: "IX_KeyResults_AssignedTo",
                table: "KeyResults");

            migrationBuilder.DropColumn(
                name: "Color",
                table: "Todolists");

            migrationBuilder.DropColumn(
                name: "FileExtension",
                table: "Todolists");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "Todolists");

            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "Todolists");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "Todolists");

            migrationBuilder.DropColumn(
                name: "MasterRecordId",
                table: "Todolists");

            migrationBuilder.DropColumn(
                name: "ModuleId",
                table: "Todolists");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Todolists");

            migrationBuilder.DropColumn(
                name: "AssignedTo",
                table: "KeyResults");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "KeyResults");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "KeyResults");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "KeyResults");

            migrationBuilder.AlterColumn<int>(
                name: "Progress",
                table: "Todolists",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TaskId",
                table: "Todolists",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "KeyResults",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ResultType",
                table: "KeyResults",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ObjectiveId",
                table: "KeyResults",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                table: "KeyResults",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Progress",
                table: "KeyResults",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Score",
                table: "KeyResults",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "KeyResults",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<long>(
                name: "UserId",
                table: "KeyResults",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_KeyResults_UserId",
                table: "KeyResults",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectiveActions_NCSourceId",
                table: "CorrectiveActions",
                column: "NCSourceId");

            migrationBuilder.AddForeignKey(
                name: "FK_CorrectiveActions_NCSources_NCSourceId",
                table: "CorrectiveActions",
                column: "NCSourceId",
                principalTable: "NCSources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_KeyResults_Objectives_ObjectiveId",
                table: "KeyResults",
                column: "ObjectiveId",
                principalTable: "Objectives",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_KeyResults_AbpUsers_UserId",
                table: "KeyResults",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
