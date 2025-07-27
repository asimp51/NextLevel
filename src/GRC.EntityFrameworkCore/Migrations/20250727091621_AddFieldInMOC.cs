using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddFieldInMOC : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AffectedStakeholders",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Benefit",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChangeDuration",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CommunicationPlan",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CostDetails",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DocumentationUpdates",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImpactAssessment",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ImplementationClosingDate",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImplementationNotes",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImplementationPlan",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ImplementationStatus",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IsFormalStudy",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IsFormalTraining",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostEvaluationMethod",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostEvaluationResult",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProcessId",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Reason",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResourceRequired",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RiskAssessment",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StudyDetails",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TrainingDetails",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ManagementOfChanges_ProcessId",
                table: "ManagementOfChanges",
                column: "ProcessId");

            migrationBuilder.AddForeignKey(
                name: "FK_ManagementOfChanges_BIProcesses_ProcessId",
                table: "ManagementOfChanges",
                column: "ProcessId",
                principalTable: "BIProcesses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ManagementOfChanges_BIProcesses_ProcessId",
                table: "ManagementOfChanges");

            migrationBuilder.DropIndex(
                name: "IX_ManagementOfChanges_ProcessId",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "AffectedStakeholders",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "Benefit",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "ChangeDuration",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "CommunicationPlan",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "CostDetails",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "DocumentationUpdates",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "ImpactAssessment",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "ImplementationClosingDate",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "ImplementationNotes",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "ImplementationPlan",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "ImplementationStatus",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "IsFormalStudy",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "IsFormalTraining",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "PostEvaluationMethod",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "PostEvaluationResult",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "ProcessId",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "Reason",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "ResourceRequired",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "RiskAssessment",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "StudyDetails",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "TrainingDetails",
                table: "ManagementOfChanges");
        }
    }
}
