using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addParentIdIntenant : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "AbpTenants",
                maxLength: 95,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsCompany",
                table: "AbpTenants",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ParentId",
                table: "AbpTenants",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AbpTenants_ParentId",
                table: "AbpTenants",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_AbpTenants_AbpTenants_ParentId",
                table: "AbpTenants",
                column: "ParentId",
                principalTable: "AbpTenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AbpTenants_AbpTenants_ParentId",
                table: "AbpTenants");

            migrationBuilder.DropIndex(
                name: "IX_AbpTenants_ParentId",
                table: "AbpTenants");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "AbpTenants");

            migrationBuilder.DropColumn(
                name: "IsCompany",
                table: "AbpTenants");

            migrationBuilder.DropColumn(
                name: "ParentId",
                table: "AbpTenants");
        }
    }
}
