using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addnewfieldsinDocumentManagement : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProcessOwner",
                table: "DocumentManagements",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Purpose",
                table: "DocumentManagements",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Scope",
                table: "DocumentManagements",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProcessOwner",
                table: "DocumentManagements");

            migrationBuilder.DropColumn(
                name: "Purpose",
                table: "DocumentManagements");

            migrationBuilder.DropColumn(
                name: "Scope",
                table: "DocumentManagements");
        }
    }
}
