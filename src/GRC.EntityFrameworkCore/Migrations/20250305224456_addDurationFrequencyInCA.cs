using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addDurationFrequencyInCA : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CorrectionVerificationDuration",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CorrectionVerificationFrequency",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CorrectiveDuration",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CorrectiveFrequency",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReviewApprovalDuration",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReviewApprovalFrequency",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReviewVerificationDuration",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReviewVerificationFrequency",
                table: "CorrectiveActions",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CorrectionVerificationDuration",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "CorrectionVerificationFrequency",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "CorrectiveDuration",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "CorrectiveFrequency",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "ReviewApprovalDuration",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "ReviewApprovalFrequency",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "ReviewVerificationDuration",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "ReviewVerificationFrequency",
                table: "CorrectiveActions");
        }
    }
}
