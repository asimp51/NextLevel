using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_BCExercise : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCExercises",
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
                    Name = table.Column<string>(nullable: false),
                    Description = table.Column<string>(nullable: true),
                    ScheduledDate = table.Column<DateTime>(nullable: true),
                    Duration = table.Column<int>(nullable: true),
                    Objectives = table.Column<string>(nullable: true),
                    Scope = table.Column<string>(nullable: true),
                    Scenario = table.Column<string>(nullable: true),
                    Criteria = table.Column<string>(nullable: true),
                    Participants = table.Column<string>(nullable: true),
                    Resources = table.Column<string>(nullable: true),
                    Notes = table.Column<string>(nullable: true),
                    ExerciseTypeId = table.Column<int>(nullable: true),
                    DifficultyTypeId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCExercises", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCExercises_DifficultyTypes_DifficultyTypeId",
                        column: x => x.DifficultyTypeId,
                        principalTable: "DifficultyTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BCExercises_ExerciseTypes_ExerciseTypeId",
                        column: x => x.ExerciseTypeId,
                        principalTable: "ExerciseTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCExercises_DifficultyTypeId",
                table: "BCExercises",
                column: "DifficultyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_BCExercises_ExerciseTypeId",
                table: "BCExercises",
                column: "ExerciseTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_BCExercises_TenantId",
                table: "BCExercises",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCExercises");
        }
    }
}
