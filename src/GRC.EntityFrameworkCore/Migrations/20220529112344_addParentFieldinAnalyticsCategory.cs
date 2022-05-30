using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addParentFieldinAnalyticsCategory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "AnayticsCategories",
                maxLength: 95,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ParentId",
                table: "AnayticsCategories",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnayticsCategories_ParentId",
                table: "AnayticsCategories",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_AnayticsCategories_AnayticsCategories_ParentId",
                table: "AnayticsCategories",
                column: "ParentId",
                principalTable: "AnayticsCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnayticsCategories_AnayticsCategories_ParentId",
                table: "AnayticsCategories");

            migrationBuilder.DropIndex(
                name: "IX_AnayticsCategories_ParentId",
                table: "AnayticsCategories");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "AnayticsCategories");

            migrationBuilder.DropColumn(
                name: "ParentId",
                table: "AnayticsCategories");
        }
    }
}
