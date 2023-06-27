using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddNameAndApproveInFromEntry : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FormName",
                table: "FormEntries",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IsApproved",
                table: "FormEntries",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FormName",
                table: "FormEntries");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "FormEntries");
        }
    }
}
