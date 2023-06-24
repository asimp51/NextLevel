using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class renameFormBuilder : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "FormBuilders");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "FormBuilders");

            migrationBuilder.AddColumn<string>(
                name: "FormDescription",
                table: "FormBuilders",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FormName",
                table: "FormBuilders",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FormDescription",
                table: "FormBuilders");

            migrationBuilder.DropColumn(
                name: "FormName",
                table: "FormBuilders");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "FormBuilders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "FormBuilders",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
