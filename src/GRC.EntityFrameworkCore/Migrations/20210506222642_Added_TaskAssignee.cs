using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_TaskAssignee : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TaskAssignees",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    TenantId = table.Column<int>(nullable: true),
                    AssignedTo = table.Column<long>(nullable: true),
                    AgendaTaskId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskAssignees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskAssignees_AgendaTasks_AgendaTaskId",
                        column: x => x.AgendaTaskId,
                        principalTable: "AgendaTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TaskAssignees_AbpUsers_AssignedTo",
                        column: x => x.AssignedTo,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TaskAssignees_AgendaTaskId",
                table: "TaskAssignees",
                column: "AgendaTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskAssignees_AssignedTo",
                table: "TaskAssignees",
                column: "AssignedTo");

            migrationBuilder.CreateIndex(
                name: "IX_TaskAssignees_TenantId",
                table: "TaskAssignees",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TaskAssignees");
        }
    }
}
