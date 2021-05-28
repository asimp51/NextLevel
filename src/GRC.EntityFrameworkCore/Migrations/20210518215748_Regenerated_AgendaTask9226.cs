using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_AgendaTask9226 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "AssignedTo",
                table: "AgendaTasks",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<int>(
                name: "AgendaMinuteId",
                table: "AgendaTasks",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_AgendaTasks_AgendaMinuteId",
                table: "AgendaTasks",
                column: "AgendaMinuteId");

            migrationBuilder.CreateIndex(
                name: "IX_AgendaTasks_AssignedTo",
                table: "AgendaTasks",
                column: "AssignedTo");

            migrationBuilder.AddForeignKey(
                name: "FK_AgendaTasks_AgendaMinutes_AgendaMinuteId",
                table: "AgendaTasks",
                column: "AgendaMinuteId",
                principalTable: "AgendaMinutes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AgendaTasks_AbpUsers_AssignedTo",
                table: "AgendaTasks",
                column: "AssignedTo",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AgendaTasks_AgendaMinutes_AgendaMinuteId",
                table: "AgendaTasks");

            migrationBuilder.DropForeignKey(
                name: "FK_AgendaTasks_AbpUsers_AssignedTo",
                table: "AgendaTasks");

            migrationBuilder.DropIndex(
                name: "IX_AgendaTasks_AgendaMinuteId",
                table: "AgendaTasks");

            migrationBuilder.DropIndex(
                name: "IX_AgendaTasks_AssignedTo",
                table: "AgendaTasks");

            migrationBuilder.AlterColumn<long>(
                name: "AssignedTo",
                table: "AgendaTasks",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AgendaMinuteId",
                table: "AgendaTasks",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);
        }
    }
}
