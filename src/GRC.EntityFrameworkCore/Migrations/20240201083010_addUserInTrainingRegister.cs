using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addUserInTrainingRegister : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "UserId",
                table: "TrainingRegisters",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrainingRegisters_UserId",
                table: "TrainingRegisters",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingRegisters_AbpUsers_UserId",
                table: "TrainingRegisters",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrainingRegisters_AbpUsers_UserId",
                table: "TrainingRegisters");

            migrationBuilder.DropIndex(
                name: "IX_TrainingRegisters_UserId",
                table: "TrainingRegisters");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "TrainingRegisters");
        }
    }
}
