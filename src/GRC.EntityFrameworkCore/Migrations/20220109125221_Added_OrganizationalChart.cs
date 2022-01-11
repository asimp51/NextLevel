using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_OrganizationalChart : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LTDesignations_LTDesignations_ParentId",
                table: "LTDesignations");

            migrationBuilder.DropIndex(
                name: "IX_LTDesignations_ParentId",
                table: "LTDesignations");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "LTDesignations");

            migrationBuilder.DropColumn(
                name: "ParentId",
                table: "LTDesignations");

            migrationBuilder.CreateTable(
                name: "OrganizationalCharts",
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
                    ParentId = table.Column<long>(nullable: true),
                    UserId = table.Column<long>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationalCharts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrganizationalCharts_AbpUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationalCharts_TenantId",
                table: "OrganizationalCharts",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationalCharts_UserId",
                table: "OrganizationalCharts",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrganizationalCharts");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "LTDesignations",
                type: "nvarchar(95)",
                maxLength: 95,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ParentId",
                table: "LTDesignations",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LTDesignations_ParentId",
                table: "LTDesignations",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_LTDesignations_LTDesignations_ParentId",
                table: "LTDesignations",
                column: "ParentId",
                principalTable: "LTDesignations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
