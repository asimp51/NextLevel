using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_SkillSetResult : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SkillSetRoles_Trainings_TrainingId",
                table: "SkillSetRoles");

            migrationBuilder.DropIndex(
                name: "IX_SkillSetRoles_TrainingId",
                table: "SkillSetRoles");

            migrationBuilder.DropColumn(
                name: "MBytes",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "MContentType",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "MFileExtension",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "MFileName",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "ManagerAssessmentId",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "ManagerNoted",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "SBytes",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "SContentType",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "SFileExtension",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "SFileName",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "SelfAssessmentId",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "SelfNotes",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "TrainingId",
                table: "SkillSetRoles");

            migrationBuilder.AlterColumn<int>(
                name: "ExpiryNo",
                table: "Trainings",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ExpiryFrequency",
                table: "Trainings",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<byte[]>(
                name: "Bytes",
                table: "TrainingRegisters",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "TrainingRegisters",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                table: "TrainingRegisters",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "TrainingRegisters",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UserId",
                table: "SkillSetTrainings",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SkillSetResults",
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
                    SelfNotes = table.Column<string>(nullable: true),
                    ManagerNotes = table.Column<string>(nullable: true),
                    SelfAssessmentId = table.Column<int>(nullable: true),
                    ManagerAssessmentId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkillSetResults", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SkillSetTrainings_UserId",
                table: "SkillSetTrainings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillSetResults_TenantId",
                table: "SkillSetResults",
                column: "TenantId");

            migrationBuilder.AddForeignKey(
                name: "FK_SkillSetTrainings_AbpUsers_UserId",
                table: "SkillSetTrainings",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SkillSetTrainings_AbpUsers_UserId",
                table: "SkillSetTrainings");

            migrationBuilder.DropTable(
                name: "SkillSetResults");

            migrationBuilder.DropIndex(
                name: "IX_SkillSetTrainings_UserId",
                table: "SkillSetTrainings");

            migrationBuilder.DropColumn(
                name: "Bytes",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "FileExtension",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "SkillSetTrainings");

            migrationBuilder.AlterColumn<int>(
                name: "ExpiryNo",
                table: "Trainings",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ExpiryFrequency",
                table: "Trainings",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "MBytes",
                table: "TrainingRegisters",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MContentType",
                table: "TrainingRegisters",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MFileExtension",
                table: "TrainingRegisters",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MFileName",
                table: "TrainingRegisters",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ManagerAssessmentId",
                table: "TrainingRegisters",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManagerNoted",
                table: "TrainingRegisters",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "SBytes",
                table: "TrainingRegisters",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SContentType",
                table: "TrainingRegisters",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SFileExtension",
                table: "TrainingRegisters",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SFileName",
                table: "TrainingRegisters",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SelfAssessmentId",
                table: "TrainingRegisters",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SelfNotes",
                table: "TrainingRegisters",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TrainingId",
                table: "SkillSetRoles",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SkillSetRoles_TrainingId",
                table: "SkillSetRoles",
                column: "TrainingId");

            migrationBuilder.AddForeignKey(
                name: "FK_SkillSetRoles_Trainings_TrainingId",
                table: "SkillSetRoles",
                column: "TrainingId",
                principalTable: "Trainings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
