using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addCustomWorkflowFieldsInProjectFileWorkflow : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AcknowledgedDate",
                table: "ProjectFileWorkflows",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsAcknowledged",
                table: "ProjectFileWorkflows",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsParallelStep",
                table: "ProjectFileWorkflows",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsReviewed",
                table: "ProjectFileWorkflows",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSigned",
                table: "ProjectFileWorkflows",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewedDate",
                table: "ProjectFileWorkflows",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SignatureData",
                table: "ProjectFileWorkflows",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SignedDate",
                table: "ProjectFileWorkflows",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StageName",
                table: "ProjectFileWorkflows",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StageNumber",
                table: "ProjectFileWorkflows",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StepOrder",
                table: "ProjectFileWorkflows",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WorkflowStepType",
                table: "ProjectFileWorkflows",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AcknowledgedDate",
                table: "ProjectFileWorkflows");

            migrationBuilder.DropColumn(
                name: "IsAcknowledged",
                table: "ProjectFileWorkflows");

            migrationBuilder.DropColumn(
                name: "IsParallelStep",
                table: "ProjectFileWorkflows");

            migrationBuilder.DropColumn(
                name: "IsReviewed",
                table: "ProjectFileWorkflows");

            migrationBuilder.DropColumn(
                name: "IsSigned",
                table: "ProjectFileWorkflows");

            migrationBuilder.DropColumn(
                name: "ReviewedDate",
                table: "ProjectFileWorkflows");

            migrationBuilder.DropColumn(
                name: "SignatureData",
                table: "ProjectFileWorkflows");

            migrationBuilder.DropColumn(
                name: "SignedDate",
                table: "ProjectFileWorkflows");

            migrationBuilder.DropColumn(
                name: "StageName",
                table: "ProjectFileWorkflows");

            migrationBuilder.DropColumn(
                name: "StageNumber",
                table: "ProjectFileWorkflows");

            migrationBuilder.DropColumn(
                name: "StepOrder",
                table: "ProjectFileWorkflows");

            migrationBuilder.DropColumn(
                name: "WorkflowStepType",
                table: "ProjectFileWorkflows");
        }
    }
}
