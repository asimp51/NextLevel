using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class updateFive5likeOU : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "FiveWhies",
                maxLength: 95,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FiveWhies_ParentId",
                table: "FiveWhies",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_FiveWhies_FiveWhies_ParentId",
                table: "FiveWhies",
                column: "ParentId",
                principalTable: "FiveWhies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FiveWhies_FiveWhies_ParentId",
                table: "FiveWhies");

            migrationBuilder.DropIndex(
                name: "IX_FiveWhies_ParentId",
                table: "FiveWhies");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "FiveWhies",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 95);
        }
    }
}
