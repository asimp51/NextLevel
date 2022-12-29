using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class DocumentNameFieldinProjectFile : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DocumentName",
                table: "ProjectFiles",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DocumentName",
                table: "ProjectFiles");
        }
    }
}
