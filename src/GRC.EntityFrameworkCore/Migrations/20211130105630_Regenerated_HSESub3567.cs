using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_HSESub3567 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HSESubs_HSESites_HSESiteId",
                table: "HSESubs");

            migrationBuilder.DropIndex(
                name: "IX_HSESubs_HSESiteId",
                table: "HSESubs");

            migrationBuilder.DropColumn(
                name: "HSESiteId",
                table: "HSESubs");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "HSESiteId",
                table: "HSESubs",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HSESubs_HSESiteId",
                table: "HSESubs",
                column: "HSESiteId");

            migrationBuilder.AddForeignKey(
                name: "FK_HSESubs_HSESites_HSESiteId",
                table: "HSESubs",
                column: "HSESiteId",
                principalTable: "HSESites",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
