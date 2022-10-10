using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class changeinTaskSubTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Icon",
                table: "TaskStatuses",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SerialNo",
                table: "TaskStatuses",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Icon",
                table: "TaskPriorities",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Icon",
                table: "TaskStatuses");

            migrationBuilder.DropColumn(
                name: "SerialNo",
                table: "TaskStatuses");

            migrationBuilder.DropColumn(
                name: "Icon",
                table: "TaskPriorities");
        }
    }
}
