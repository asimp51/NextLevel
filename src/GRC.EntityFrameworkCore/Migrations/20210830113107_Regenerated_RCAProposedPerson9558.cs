using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_RCAProposedPerson9558 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RCAProposedPersons",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenantId = table.Column<int>(nullable: true),
                    CorrectiveActionId = table.Column<int>(nullable: true),
                    UserId = table.Column<long>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RCAProposedPersons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RCAProposedPersons_CorrectiveActions_CorrectiveActionId",
                        column: x => x.CorrectiveActionId,
                        principalTable: "CorrectiveActions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RCAProposedPersons_AbpUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RCAProposedPersons_CorrectiveActionId",
                table: "RCAProposedPersons",
                column: "CorrectiveActionId");

            migrationBuilder.CreateIndex(
                name: "IX_RCAProposedPersons_TenantId",
                table: "RCAProposedPersons",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_RCAProposedPersons_UserId",
                table: "RCAProposedPersons",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RCAProposedPersons");
        }
    }
}
