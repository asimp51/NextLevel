using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class adddesignationmigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_AbpUsers_DesignationId",
                table: "AbpUsers",
                column: "DesignationId");

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUsers_LTDesignations_DesignationId",
                table: "AbpUsers",
                column: "DesignationId",
                principalTable: "LTDesignations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AbpUsers_LTDesignations_DesignationId",
                table: "AbpUsers");

            migrationBuilder.DropIndex(
                name: "IX_AbpUsers_DesignationId",
                table: "AbpUsers");
        }
    }
}
