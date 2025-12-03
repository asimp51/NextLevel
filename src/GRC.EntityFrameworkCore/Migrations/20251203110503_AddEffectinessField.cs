using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddEffectinessField : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssessmentMode",
                table: "RiskMitigations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ControlCategory",
                table: "RiskMitigations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ControlFrequency",
                table: "RiskMitigations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ControlName",
                table: "RiskMitigations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ControlResponsibility",
                table: "RiskMitigations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ControlType",
                table: "RiskMitigations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MitigationEvalData",
                table: "RiskMitigations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Question1Answer",
                table: "RiskMitigations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Question2Answer",
                table: "RiskMitigations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Question3Answer",
                table: "RiskMitigations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Question4Answer",
                table: "RiskMitigations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssessmentMode",
                table: "RiskControls",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ControlCategory",
                table: "RiskControls",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ControlEvalData",
                table: "RiskControls",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ControlFrequency",
                table: "RiskControls",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ControlName",
                table: "RiskControls",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ControlResponsibility",
                table: "RiskControls",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ControlType",
                table: "RiskControls",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Question1Answer",
                table: "RiskControls",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Question2Answer",
                table: "RiskControls",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Question3Answer",
                table: "RiskControls",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Question4Answer",
                table: "RiskControls",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssessmentMode",
                table: "RiskMitigations");

            migrationBuilder.DropColumn(
                name: "ControlCategory",
                table: "RiskMitigations");

            migrationBuilder.DropColumn(
                name: "ControlFrequency",
                table: "RiskMitigations");

            migrationBuilder.DropColumn(
                name: "ControlName",
                table: "RiskMitigations");

            migrationBuilder.DropColumn(
                name: "ControlResponsibility",
                table: "RiskMitigations");

            migrationBuilder.DropColumn(
                name: "ControlType",
                table: "RiskMitigations");

            migrationBuilder.DropColumn(
                name: "MitigationEvalData",
                table: "RiskMitigations");

            migrationBuilder.DropColumn(
                name: "Question1Answer",
                table: "RiskMitigations");

            migrationBuilder.DropColumn(
                name: "Question2Answer",
                table: "RiskMitigations");

            migrationBuilder.DropColumn(
                name: "Question3Answer",
                table: "RiskMitigations");

            migrationBuilder.DropColumn(
                name: "Question4Answer",
                table: "RiskMitigations");

            migrationBuilder.DropColumn(
                name: "AssessmentMode",
                table: "RiskControls");

            migrationBuilder.DropColumn(
                name: "ControlCategory",
                table: "RiskControls");

            migrationBuilder.DropColumn(
                name: "ControlEvalData",
                table: "RiskControls");

            migrationBuilder.DropColumn(
                name: "ControlFrequency",
                table: "RiskControls");

            migrationBuilder.DropColumn(
                name: "ControlName",
                table: "RiskControls");

            migrationBuilder.DropColumn(
                name: "ControlResponsibility",
                table: "RiskControls");

            migrationBuilder.DropColumn(
                name: "ControlType",
                table: "RiskControls");

            migrationBuilder.DropColumn(
                name: "Question1Answer",
                table: "RiskControls");

            migrationBuilder.DropColumn(
                name: "Question2Answer",
                table: "RiskControls");

            migrationBuilder.DropColumn(
                name: "Question3Answer",
                table: "RiskControls");

            migrationBuilder.DropColumn(
                name: "Question4Answer",
                table: "RiskControls");
        }
    }
}
