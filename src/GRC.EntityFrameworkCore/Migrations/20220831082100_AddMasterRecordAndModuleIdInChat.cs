using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddMasterRecordAndModuleIdInChat : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MasterRecordId",
                table: "AppChatMessages",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ModuleId",
                table: "AppChatMessages",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ModuleName",
                table: "AppChatMessages",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MasterRecordId",
                table: "AppChatMessages");

            migrationBuilder.DropColumn(
                name: "ModuleId",
                table: "AppChatMessages");

            migrationBuilder.DropColumn(
                name: "ModuleName",
                table: "AppChatMessages");
        }
    }
}
