using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_TodoAssignee : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "Completiondate",
                table: "Todolists",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Duration",
                table: "Todolists",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Startdate",
                table: "Todolists",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TodoAssignees",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationTime = table.Column<DateTime>(nullable: false),
                    CreatorUserId = table.Column<long>(nullable: true),
                    LastModificationTime = table.Column<DateTime>(nullable: true),
                    LastModifierUserId = table.Column<long>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeleterUserId = table.Column<long>(nullable: true),
                    DeletionTime = table.Column<DateTime>(nullable: true),
                    TenantId = table.Column<int>(nullable: true),
                    TodolistId = table.Column<int>(nullable: true),
                    UserId = table.Column<long>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TodoAssignees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TodoAssignees_Todolists_TodolistId",
                        column: x => x.TodolistId,
                        principalTable: "Todolists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TodoAssignees_AbpUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TodoAssignees_TenantId",
                table: "TodoAssignees",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_TodoAssignees_TodolistId",
                table: "TodoAssignees",
                column: "TodolistId");

            migrationBuilder.CreateIndex(
                name: "IX_TodoAssignees_UserId",
                table: "TodoAssignees",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TodoAssignees");

            migrationBuilder.DropColumn(
                name: "Completiondate",
                table: "Todolists");

            migrationBuilder.DropColumn(
                name: "Duration",
                table: "Todolists");

            migrationBuilder.DropColumn(
                name: "Startdate",
                table: "Todolists");
        }
    }
}
