using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class changesinProjectFileAndMOC : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "DocumentTemplateType",
                table: "ProjectFiles",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<byte[]>(
                name: "Bytes",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CreateOrEditRiskIdentificationDto",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ControlLimit = table.Column<int>(nullable: true),
                    Remarks = table.Column<string>(nullable: true),
                    RiskCategoryId = table.Column<int>(nullable: true),
                    ManagementOfChangeId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreateOrEditRiskIdentificationDto", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CreateOrEditRiskIdentificationDto_ManagementOfChanges_ManagementOfChangeId",
                        column: x => x.ManagementOfChangeId,
                        principalTable: "ManagementOfChanges",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CreateOrEditRiskIdentificationDto_ManagementOfChangeId",
                table: "CreateOrEditRiskIdentificationDto",
                column: "ManagementOfChangeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CreateOrEditRiskIdentificationDto");

            migrationBuilder.DropColumn(
                name: "Bytes",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "FileExtension",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "ManagementOfChanges");

            migrationBuilder.AlterColumn<int>(
                name: "DocumentTemplateType",
                table: "ProjectFiles",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);
        }
    }
}
