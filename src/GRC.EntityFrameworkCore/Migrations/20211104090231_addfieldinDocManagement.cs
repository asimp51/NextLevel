using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addfieldinDocManagement : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DocumentCode",
                table: "DocumentManagements",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DocumentVersion",
                table: "DocumentManagements",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Statement",
                table: "DocumentManagements",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DocumentCode",
                table: "DocumentManagements");

            migrationBuilder.DropColumn(
                name: "DocumentVersion",
                table: "DocumentManagements");

            migrationBuilder.DropColumn(
                name: "Statement",
                table: "DocumentManagements");
        }
    }
}
