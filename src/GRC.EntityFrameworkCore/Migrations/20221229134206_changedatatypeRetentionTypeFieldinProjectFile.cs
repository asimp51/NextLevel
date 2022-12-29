using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class changedatatypeRetentionTypeFieldinProjectFile : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "RetentionType",
                table: "ProjectFiles",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "RetentionType",
                table: "ProjectFiles",
                type: "bit",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);
        }
    }
}
