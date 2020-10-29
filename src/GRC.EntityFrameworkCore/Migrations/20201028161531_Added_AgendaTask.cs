using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_AgendaTask : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AgendaTasks",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    TenantId = table.Column<int>(nullable: true),
                    AgendaMinuteId = table.Column<int>(nullable: false),
                    TaskDetail = table.Column<string>(nullable: true),
                    TargetDate = table.Column<DateTime>(nullable: false),
                    AssignedTo = table.Column<long>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgendaTasks", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AgendaTasks_TenantId",
                table: "AgendaTasks",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AgendaTasks");
        }
    }
}
