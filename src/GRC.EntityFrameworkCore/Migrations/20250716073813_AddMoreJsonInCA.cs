using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddMoreJsonInCA : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContainmentVerificationHistory",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProposedActionApprovalHistory",
                table: "CorrectiveActions",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContainmentVerificationHistory",
                table: "CorrectiveActions");

            migrationBuilder.DropColumn(
                name: "ProposedActionApprovalHistory",
                table: "CorrectiveActions");
        }
    }
}
