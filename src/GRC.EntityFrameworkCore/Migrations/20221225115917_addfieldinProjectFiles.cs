using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addfieldinProjectFiles : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "ShowMetadata",
                table: "ProjectFiles",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ShowRelatedFile",
                table: "ProjectFiles",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShowRelatedFile",
                table: "ProjectFiles");

            migrationBuilder.AlterColumn<bool>(
                name: "ShowMetadata",
                table: "ProjectFiles",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool));
        }
    }
}
