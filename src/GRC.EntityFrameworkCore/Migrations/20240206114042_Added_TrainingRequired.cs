using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_TrainingRequired : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "ManagerId",
                table: "SkillSetResults",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ManagerValidateDate",
                table: "SkillSetResults",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextAssessmentDate",
                table: "SkillSetResults",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ParentId",
                table: "SkillSetResults",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SelfValidateDate",
                table: "SkillSetResults",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TrainingRequireds",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationTime = table.Column<DateTime>(nullable: false),
                    CreatorUserId = table.Column<long>(nullable: true),
                    LastModificationTime = table.Column<DateTime>(nullable: true),
                    LastModifierUserId = table.Column<long>(nullable: true),
                    TenantId = table.Column<int>(nullable: true),
                    Title = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    UserId = table.Column<long>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingRequireds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrainingRequireds_AbpUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TrainingRequireds_TenantId",
                table: "TrainingRequireds",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingRequireds_UserId",
                table: "TrainingRequireds",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TrainingRequireds");

            migrationBuilder.DropColumn(
                name: "ManagerId",
                table: "SkillSetResults");

            migrationBuilder.DropColumn(
                name: "ManagerValidateDate",
                table: "SkillSetResults");

            migrationBuilder.DropColumn(
                name: "NextAssessmentDate",
                table: "SkillSetResults");

            migrationBuilder.DropColumn(
                name: "ParentId",
                table: "SkillSetResults");

            migrationBuilder.DropColumn(
                name: "SelfValidateDate",
                table: "SkillSetResults");
        }
    }
}
