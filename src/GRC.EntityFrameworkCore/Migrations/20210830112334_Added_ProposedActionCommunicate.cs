using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_ProposedActionCommunicate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "IsAccepted",
                table: "CorrectiveActions",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "CorrectiveActions",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ProposedActionCommunicates",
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
                    table.PrimaryKey("PK_ProposedActionCommunicates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProposedActionCommunicates_CorrectiveActions_CorrectiveActionId",
                        column: x => x.CorrectiveActionId,
                        principalTable: "CorrectiveActions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProposedActionCommunicates_AbpUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProposedActionCommunicates_CorrectiveActionId",
                table: "ProposedActionCommunicates",
                column: "CorrectiveActionId");

            migrationBuilder.CreateIndex(
                name: "IX_ProposedActionCommunicates_TenantId",
                table: "ProposedActionCommunicates",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_ProposedActionCommunicates_UserId",
                table: "ProposedActionCommunicates",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProposedActionCommunicates");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "CorrectiveActions");

            migrationBuilder.AlterColumn<bool>(
                name: "IsAccepted",
                table: "CorrectiveActions",
                type: "bit",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);
        }
    }
}
