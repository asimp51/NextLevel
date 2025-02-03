using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddSignedByAndTagFiled : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SignedBy",
                table: "DocumentManagements",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Tags",
                table: "DocumentManagements",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SignedBy",
                table: "DocumentManagements");

            migrationBuilder.DropColumn(
                name: "Tags",
                table: "DocumentManagements");
        }
    }
}
