using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddParentIdToSalesVisit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ActionsJson",
                table: "SalesVisits",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ParentId",
                table: "SalesVisits",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SalesVisits_ParentId",
                table: "SalesVisits",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesVisits_SalesVisits_ParentId",
                table: "SalesVisits",
                column: "ParentId",
                principalTable: "SalesVisits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SalesVisits_SalesVisits_ParentId",
                table: "SalesVisits");

            migrationBuilder.DropIndex(
                name: "IX_SalesVisits_ParentId",
                table: "SalesVisits");

            migrationBuilder.DropColumn(
                name: "ActionsJson",
                table: "SalesVisits");

            migrationBuilder.DropColumn(
                name: "ParentId",
                table: "SalesVisits");
        }
    }
}
