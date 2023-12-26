using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addStorageInfoInTenantTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ClientKeyId",
                table: "AbpTenants",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClientKeySecret",
                table: "AbpTenants",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FileStorageProvider",
                table: "AbpTenants",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FileStorageSpace",
                table: "AbpTenants",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClientKeyId",
                table: "AbpTenants");

            migrationBuilder.DropColumn(
                name: "ClientKeySecret",
                table: "AbpTenants");

            migrationBuilder.DropColumn(
                name: "FileStorageProvider",
                table: "AbpTenants");

            migrationBuilder.DropColumn(
                name: "FileStorageSpace",
                table: "AbpTenants");
        }
    }
}
