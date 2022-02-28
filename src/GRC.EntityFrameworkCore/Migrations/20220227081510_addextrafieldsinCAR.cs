using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addextrafieldsinCAR : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "IsProposedRequired",
                table: "CorrectiveActions",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<int>(
                name: "IsApproved",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IsProposedCorrectionActionValid",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IsProposedValid",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProposedCorrectionActionValid",
                table: "CorrectiveActions",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "IsProposedCorrectionActionValid",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "IsProposedValid",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "ProposedCorrectionActionValid",
                table: "CorrectiveActions");

            migrationBuilder.AlterColumn<bool>(
                name: "IsProposedRequired",
                table: "CorrectiveActions",
                type: "bit",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);
        }
    }
}
