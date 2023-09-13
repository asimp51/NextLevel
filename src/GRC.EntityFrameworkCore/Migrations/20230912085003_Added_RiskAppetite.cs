using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_RiskAppetite : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "RiskTypes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "RiskAppetites",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationTime = table.Column<DateTime>(nullable: false),
                    CreatorUserId = table.Column<long>(nullable: true),
                    LastModificationTime = table.Column<DateTime>(nullable: true),
                    LastModifierUserId = table.Column<long>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeleterUserId = table.Column<long>(nullable: true),
                    DeletionTime = table.Column<DateTime>(nullable: true),
                    TenantId = table.Column<int>(nullable: true),
                    AppetiteId = table.Column<int>(nullable: true),
                    Qualitative = table.Column<string>(nullable: true),
                    Quantitative = table.Column<string>(nullable: true),
                    Custom = table.Column<string>(nullable: true),
                    SelectedId = table.Column<int>(nullable: true),
                    SliderValue = table.Column<decimal>(nullable: true),
                    RiskTypeId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskAppetites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RiskAppetites_RiskTypes_RiskTypeId",
                        column: x => x.RiskTypeId,
                        principalTable: "RiskTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RiskAppetites_RiskTypeId",
                table: "RiskAppetites",
                column: "RiskTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskAppetites_TenantId",
                table: "RiskAppetites",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RiskAppetites");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "RiskTypes");
        }
    }
}
