using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_HSEMain2352 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "HSESiteId",
                table: "HSEMains",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HSEMains_HSESiteId",
                table: "HSEMains",
                column: "HSESiteId");

            migrationBuilder.AddForeignKey(
                name: "FK_HSEMains_HSESites_HSESiteId",
                table: "HSEMains",
                column: "HSESiteId",
                principalTable: "HSESites",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HSEMains_HSESites_HSESiteId",
                table: "HSEMains");

            migrationBuilder.DropIndex(
                name: "IX_HSEMains_HSESiteId",
                table: "HSEMains");

            migrationBuilder.DropColumn(
                name: "HSESiteId",
                table: "HSEMains");
        }
    }
}
