using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_EventSubCategory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "ParentId",
                table: "LTDesignations",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "DesignationTitle",
                table: "LTDesignations",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "LTDesignations",
                maxLength: 95,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "EventSubCategories",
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
                    SubCategory = table.Column<string>(nullable: true),
                    EventId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventSubCategories", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LTDesignations_ParentId",
                table: "LTDesignations",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_EventSubCategories_TenantId",
                table: "EventSubCategories",
                column: "TenantId");

            migrationBuilder.AddForeignKey(
                name: "FK_LTDesignations_LTDesignations_ParentId",
                table: "LTDesignations",
                column: "ParentId",
                principalTable: "LTDesignations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LTDesignations_LTDesignations_ParentId",
                table: "LTDesignations");

            migrationBuilder.DropTable(
                name: "EventSubCategories");

            migrationBuilder.DropIndex(
                name: "IX_LTDesignations_ParentId",
                table: "LTDesignations");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "LTDesignations");

            migrationBuilder.AlterColumn<int>(
                name: "ParentId",
                table: "LTDesignations",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DesignationTitle",
                table: "LTDesignations",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string));
        }
    }
}
