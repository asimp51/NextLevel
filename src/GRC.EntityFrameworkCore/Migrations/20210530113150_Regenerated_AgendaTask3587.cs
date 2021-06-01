using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_AgendaTask3587 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AgendaTasks_AgendaMinutes_AgendaMinuteId",
                table: "AgendaTasks");

            migrationBuilder.DropIndex(
                name: "IX_AgendaTasks_AgendaMinuteId",
                table: "AgendaTasks");

            migrationBuilder.DropColumn(
                name: "AgendaMinuteId",
                table: "AgendaTasks");

            migrationBuilder.AddColumn<int>(
                name: "MasterRecordId",
                table: "AgendaTasks",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ResultType",
                table: "AgendaTasks",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ResultTypeName",
                table: "AgendaTasks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Score",
                table: "AgendaTasks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StartValue",
                table: "AgendaTasks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TargetValue",
                table: "AgendaTasks",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MasterRecordId",
                table: "AgendaTasks");

            migrationBuilder.DropColumn(
                name: "ResultType",
                table: "AgendaTasks");

            migrationBuilder.DropColumn(
                name: "ResultTypeName",
                table: "AgendaTasks");

            migrationBuilder.DropColumn(
                name: "Score",
                table: "AgendaTasks");

            migrationBuilder.DropColumn(
                name: "StartValue",
                table: "AgendaTasks");

            migrationBuilder.DropColumn(
                name: "TargetValue",
                table: "AgendaTasks");

            migrationBuilder.AddColumn<int>(
                name: "AgendaMinuteId",
                table: "AgendaTasks",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AgendaTasks_AgendaMinuteId",
                table: "AgendaTasks",
                column: "AgendaMinuteId");

            migrationBuilder.AddForeignKey(
                name: "FK_AgendaTasks_AgendaMinutes_AgendaMinuteId",
                table: "AgendaTasks",
                column: "AgendaMinuteId",
                principalTable: "AgendaMinutes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
