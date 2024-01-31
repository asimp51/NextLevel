using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class changeFkNamefromDepartmentToOrganizationUnit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_ProjectFiles_AbpOrganizationUnits_DepartmentId",
            //    table: "ProjectFiles");

            //migrationBuilder.DropIndex(
            //    name: "IX_ProjectFiles_DepartmentId",
            //    table: "ProjectFiles");

            //migrationBuilder.DropColumn(
            //    name: "DepartmentId",
            //    table: "ProjectFiles");

            //migrationBuilder.CreateIndex(
            //    name: "IX_ProjectFiles_OrganizationUnitId",
            //    table: "ProjectFiles",
            //    column: "OrganizationUnitId");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_ProjectFiles_AbpOrganizationUnits_OrganizationUnitId",
            //    table: "ProjectFiles",
            //    column: "OrganizationUnitId",
            //    principalTable: "AbpOrganizationUnits",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_ProjectFiles_AbpOrganizationUnits_OrganizationUnitId",
            //    table: "ProjectFiles");

            //migrationBuilder.DropIndex(
            //    name: "IX_ProjectFiles_OrganizationUnitId",
            //    table: "ProjectFiles");

            //migrationBuilder.AddColumn<long>(
            //    name: "DepartmentId",
            //    table: "ProjectFiles",
            //    type: "bigint",
            //    nullable: true);

            //migrationBuilder.CreateIndex(
            //    name: "IX_ProjectFiles_DepartmentId",
            //    table: "ProjectFiles",
            //    column: "DepartmentId");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_ProjectFiles_AbpOrganizationUnits_DepartmentId",
            //    table: "ProjectFiles",
            //    column: "DepartmentId",
            //    principalTable: "AbpOrganizationUnits",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Restrict);
        }
    }
}
