using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addextraPlanWalkthrougfieldinExercise : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Attendees",
                table: "BCExercises",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BCPlanId",
                table: "BCExercises",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Evaluation",
                table: "BCExercises",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "FacilitatorId",
                table: "BCExercises",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Facilitators",
                table: "BCExercises",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Feedback",
                table: "BCExercises",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GapIdentification",
                table: "BCExercises",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectionReviewJsonFields",
                table: "BCExercises",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Suggestion",
                table: "BCExercises",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "WalkThroughDate",
                table: "BCExercises",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "WalkThroughEndDate",
                table: "BCExercises",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "WalkThroughStartDate",
                table: "BCExercises",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BCExercises_BCPlanId",
                table: "BCExercises",
                column: "BCPlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_BCExercises_BCPlans_BCPlanId",
                table: "BCExercises",
                column: "BCPlanId",
                principalTable: "BCPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BCExercises_BCPlans_BCPlanId",
                table: "BCExercises");

            migrationBuilder.DropIndex(
                name: "IX_BCExercises_BCPlanId",
                table: "BCExercises");

            migrationBuilder.DropColumn(
                name: "Attendees",
                table: "BCExercises");

            migrationBuilder.DropColumn(
                name: "BCPlanId",
                table: "BCExercises");

            migrationBuilder.DropColumn(
                name: "Evaluation",
                table: "BCExercises");

            migrationBuilder.DropColumn(
                name: "FacilitatorId",
                table: "BCExercises");

            migrationBuilder.DropColumn(
                name: "Facilitators",
                table: "BCExercises");

            migrationBuilder.DropColumn(
                name: "Feedback",
                table: "BCExercises");

            migrationBuilder.DropColumn(
                name: "GapIdentification",
                table: "BCExercises");

            migrationBuilder.DropColumn(
                name: "SectionReviewJsonFields",
                table: "BCExercises");

            migrationBuilder.DropColumn(
                name: "Suggestion",
                table: "BCExercises");

            migrationBuilder.DropColumn(
                name: "WalkThroughDate",
                table: "BCExercises");

            migrationBuilder.DropColumn(
                name: "WalkThroughEndDate",
                table: "BCExercises");

            migrationBuilder.DropColumn(
                name: "WalkThroughStartDate",
                table: "BCExercises");
        }
    }
}
