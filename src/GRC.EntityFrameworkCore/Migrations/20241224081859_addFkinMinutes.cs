using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addFkinMinutes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_AgendaMinutes_AgendaId",
                table: "AgendaMinutes",
                column: "AgendaId");

            migrationBuilder.AddForeignKey(
                name: "FK_AgendaMinutes_ManagementReviewAgendas_AgendaId",
                table: "AgendaMinutes",
                column: "AgendaId",
                principalTable: "ManagementReviewAgendas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AgendaMinutes_ManagementReviewAgendas_AgendaId",
                table: "AgendaMinutes");

            migrationBuilder.DropIndex(
                name: "IX_AgendaMinutes_AgendaId",
                table: "AgendaMinutes");
        }
    }
}
