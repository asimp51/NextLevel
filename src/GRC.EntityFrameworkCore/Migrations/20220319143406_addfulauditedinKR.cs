using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addfulauditedinKR : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_KeyResults_AbpUsers_AssignedTo",
            //    table: "KeyResults");

            //migrationBuilder.DropIndex(
            //    name: "IX_KeyResults_AssignedTo",
            //    table: "KeyResults");

            //migrationBuilder.DropColumn(
            //    name: "AssignedTo",
            //    table: "KeyResults");

            //migrationBuilder.AddColumn<long>(
            //    name: "UserId",
            //    table: "KeyResults",
            //    nullable: true);

            //migrationBuilder.CreateIndex(
            //    name: "IX_KeyResults_UserId",
            //    table: "KeyResults",
            //    column: "UserId");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_KeyResults_AbpUsers_UserId",
            //    table: "KeyResults",
            //    column: "UserId",
            //    principalTable: "AbpUsers",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_KeyResults_AbpUsers_UserId",
            //    table: "KeyResults");

            //migrationBuilder.DropIndex(
            //    name: "IX_KeyResults_UserId",
            //    table: "KeyResults");

            //migrationBuilder.DropColumn(
            //    name: "UserId",
            //    table: "KeyResults");

            //migrationBuilder.AddColumn<long>(
            //    name: "AssignedTo",
            //    table: "KeyResults",
            //    type: "bigint",
            //    nullable: true);

            //migrationBuilder.CreateIndex(
            //    name: "IX_KeyResults_AssignedTo",
            //    table: "KeyResults",
            //    column: "AssignedTo");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_KeyResults_AbpUsers_AssignedTo",
            //    table: "KeyResults",
            //    column: "AssignedTo",
            //    principalTable: "AbpUsers",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Restrict);
        }
    }
}
