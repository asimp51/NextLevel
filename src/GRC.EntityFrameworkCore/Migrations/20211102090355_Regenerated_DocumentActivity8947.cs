using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_DocumentActivity8947 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DocumentActivities_LTDesignations_LTDesignationId",
                table: "DocumentActivities");

            migrationBuilder.DropIndex(
                name: "IX_DocumentActivities_LTDesignationId",
                table: "DocumentActivities");

            migrationBuilder.DropColumn(
                name: "LTDesignationId",
                table: "DocumentActivities");

            migrationBuilder.AddColumn<int>(
                name: "DesignationId",
                table: "DocumentActivities",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DocumentProcessId",
                table: "DocumentActivities",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DocumentActivities_DesignationId",
                table: "DocumentActivities",
                column: "DesignationId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentActivities_DocumentProcessId",
                table: "DocumentActivities",
                column: "DocumentProcessId");

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentActivities_LTDesignations_DesignationId",
                table: "DocumentActivities",
                column: "DesignationId",
                principalTable: "LTDesignations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentActivities_DocumentProcesses_DocumentProcessId",
                table: "DocumentActivities",
                column: "DocumentProcessId",
                principalTable: "DocumentProcesses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DocumentActivities_LTDesignations_DesignationId",
                table: "DocumentActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_DocumentActivities_DocumentProcesses_DocumentProcessId",
                table: "DocumentActivities");

            migrationBuilder.DropIndex(
                name: "IX_DocumentActivities_DesignationId",
                table: "DocumentActivities");

            migrationBuilder.DropIndex(
                name: "IX_DocumentActivities_DocumentProcessId",
                table: "DocumentActivities");

            migrationBuilder.DropColumn(
                name: "DesignationId",
                table: "DocumentActivities");

            migrationBuilder.DropColumn(
                name: "DocumentProcessId",
                table: "DocumentActivities");

            migrationBuilder.AddColumn<int>(
                name: "LTDesignationId",
                table: "DocumentActivities",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DocumentActivities_LTDesignationId",
                table: "DocumentActivities",
                column: "LTDesignationId");

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentActivities_LTDesignations_LTDesignationId",
                table: "DocumentActivities",
                column: "LTDesignationId",
                principalTable: "LTDesignations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
