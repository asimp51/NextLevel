using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_DocumentManagement4536 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FolderPath",
                table: "DocumentManagements",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BusinessPlanFilePath",
                table: "AbpTenants",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Mission",
                table: "AbpTenants",
                maxLength: 65536,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QualityPolicy",
                table: "AbpTenants",
                maxLength: 65536,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Vision",
                table: "AbpTenants",
                maxLength: 65536,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FolderPath",
                table: "DocumentManagements");

            migrationBuilder.DropColumn(
                name: "BusinessPlanFilePath",
                table: "AbpTenants");

            migrationBuilder.DropColumn(
                name: "Mission",
                table: "AbpTenants");

            migrationBuilder.DropColumn(
                name: "QualityPolicy",
                table: "AbpTenants");

            migrationBuilder.DropColumn(
                name: "Vision",
                table: "AbpTenants");
        }
    }
}
