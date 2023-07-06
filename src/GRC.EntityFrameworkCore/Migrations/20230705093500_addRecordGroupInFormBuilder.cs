using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addRecordGroupInFormBuilder : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RecordGroupTypeId",
                table: "FormBuilders",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FormBuilders_RecordGroupTypeId",
                table: "FormBuilders",
                column: "RecordGroupTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_FormBuilders_RecordGroupTypes_RecordGroupTypeId",
                table: "FormBuilders",
                column: "RecordGroupTypeId",
                principalTable: "RecordGroupTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FormBuilders_RecordGroupTypes_RecordGroupTypeId",
                table: "FormBuilders");

            migrationBuilder.DropIndex(
                name: "IX_FormBuilders_RecordGroupTypeId",
                table: "FormBuilders");

            migrationBuilder.DropColumn(
                name: "RecordGroupTypeId",
                table: "FormBuilders");
        }
    }
}
