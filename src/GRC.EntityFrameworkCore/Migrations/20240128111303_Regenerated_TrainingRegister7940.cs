using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_TrainingRegister7940 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ManagerAssessmentId",
                table: "TrainingRegisters",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManagerNoted",
                table: "TrainingRegisters",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SelfAssessmentId",
                table: "TrainingRegisters",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SelfNotes",
                table: "TrainingRegisters",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ManagerAssessmentId",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "ManagerNoted",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "SelfAssessmentId",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "SelfNotes",
                table: "TrainingRegisters");
        }
    }
}
