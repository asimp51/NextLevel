using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_RecordPermission : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RecordPermissions",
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
                    RecordId = table.Column<int>(nullable: true),
                    ModuleId = table.Column<int>(nullable: false),
                    View = table.Column<bool>(nullable: false),
                    Edit = table.Column<bool>(nullable: false),
                    Create = table.Column<bool>(nullable: false),
                    Delete = table.Column<bool>(nullable: false),
                    NotifiedUsers = table.Column<string>(nullable: true),
                    Filled = table.Column<bool>(nullable: false),
                    Edited = table.Column<bool>(nullable: false),
                    UserId = table.Column<long>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecordPermissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecordPermissions_AbpUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RecordPermissions_TenantId",
                table: "RecordPermissions",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_RecordPermissions_UserId",
                table: "RecordPermissions",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RecordPermissions");
        }
    }
}
