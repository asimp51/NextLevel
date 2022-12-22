using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddFieldsinProjectFilesFlow : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "RetentionMoveTo",
                table: "ProjectFiles",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "FlowType",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "MoveAfter",
                table: "ProjectFiles",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "MoveAfterId",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ShowMetadata",
                table: "ProjectFiles",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FlowType",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "MoveAfter",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "MoveAfterId",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "ShowMetadata",
                table: "ProjectFiles");

            migrationBuilder.AlterColumn<int>(
                name: "RetentionMoveTo",
                table: "ProjectFiles",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);
        }
    }
}
