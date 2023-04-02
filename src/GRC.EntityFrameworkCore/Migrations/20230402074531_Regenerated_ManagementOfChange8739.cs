using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_ManagementOfChange8739 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChangeType",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "FileExtension",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "IsImplemented",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "OtherChange",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "OtherSource",
                table: "ManagementOfChanges");

            migrationBuilder.AddColumn<string>(
                name: "CustomerEmails",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsCustomer",
                table: "ManagementOfChanges",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsCustomerNotified",
                table: "ManagementOfChanges",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDocumentModified",
                table: "ManagementOfChanges",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPersonnelTrained",
                table: "ManagementOfChanges",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "MitigationAction",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TypeOfChangeId",
                table: "ManagementOfChanges",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ManagementOfChanges_TypeOfChangeId",
                table: "ManagementOfChanges",
                column: "TypeOfChangeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ManagementOfChanges_TypeOfChanges_TypeOfChangeId",
                table: "ManagementOfChanges",
                column: "TypeOfChangeId",
                principalTable: "TypeOfChanges",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ManagementOfChanges_TypeOfChanges_TypeOfChangeId",
                table: "ManagementOfChanges");

            migrationBuilder.DropIndex(
                name: "IX_ManagementOfChanges_TypeOfChangeId",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "CustomerEmails",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "IsCustomer",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "IsCustomerNotified",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "IsDocumentModified",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "IsPersonnelTrained",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "MitigationAction",
                table: "ManagementOfChanges");

            migrationBuilder.DropColumn(
                name: "TypeOfChangeId",
                table: "ManagementOfChanges");

            migrationBuilder.AddColumn<int>(
                name: "ChangeType",
                table: "ManagementOfChanges",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                table: "ManagementOfChanges",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "ManagementOfChanges",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "ManagementOfChanges",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FileSize",
                table: "ManagementOfChanges",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IsImplemented",
                table: "ManagementOfChanges",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtherChange",
                table: "ManagementOfChanges",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtherSource",
                table: "ManagementOfChanges",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
