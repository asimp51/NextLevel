using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class changeinincidentable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IncidentInjusryBodyParts_BodyParts_BodyPartId",
                table: "IncidentInjusryBodyParts");

            //migrationBuilder.DropIndex(
            //    name: "IX_IncidentInjusryBodyParts_BodyPartId",
            //    table: "IncidentInjusryBodyParts");

            migrationBuilder.AddColumn<int>(
                name: "Age",
                table: "IncidentInjuries",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Sex",
                table: "IncidentInjuries",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DocumentTemplateType",
                table: "DocumentManagements",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Age",
                table: "IncidentInjuries");

            migrationBuilder.DropColumn(
                name: "Sex",
                table: "IncidentInjuries");

            migrationBuilder.AlterColumn<int>(
                name: "DocumentTemplateType",
                table: "DocumentManagements",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            //migrationBuilder.CreateIndex(
            //    name: "IX_IncidentInjusryBodyParts_BodyPartId",
            //    table: "IncidentInjusryBodyParts",
            //    column: "BodyPartId");

            migrationBuilder.AddForeignKey(
                name: "FK_IncidentInjusryBodyParts_BodyParts_BodyPartId",
                table: "IncidentInjusryBodyParts",
                column: "BodyPartId",
                principalTable: "BodyParts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
