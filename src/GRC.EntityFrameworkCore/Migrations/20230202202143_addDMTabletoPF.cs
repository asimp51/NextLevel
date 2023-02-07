using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addDMTabletoPF : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovalDate",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DepartmentId",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DisposalMethodId",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DocumentCategoryId",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DocumentCode",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DocumentTemplateType",
                table: "ProjectFiles",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DocumentTypeId",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextReviewDate",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "OrganizationUnitId",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProcessOwner",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Progress",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Purpose",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Scope",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Statement",
                table: "ProjectFiles",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProjectFiles_DepartmentId",
                table: "ProjectFiles",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectFiles_DisposalMethodId",
                table: "ProjectFiles",
                column: "DisposalMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectFiles_DocumentCategoryId",
                table: "ProjectFiles",
                column: "DocumentCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectFiles_DocumentTypeId",
                table: "ProjectFiles",
                column: "DocumentTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectFiles_AbpOrganizationUnits_DepartmentId",
                table: "ProjectFiles",
                column: "DepartmentId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectFiles_DisposalMethods_DisposalMethodId",
                table: "ProjectFiles",
                column: "DisposalMethodId",
                principalTable: "DisposalMethods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectFiles_DocumentCategories_DocumentCategoryId",
                table: "ProjectFiles",
                column: "DocumentCategoryId",
                principalTable: "DocumentCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectFiles_DocumentTypes_DocumentTypeId",
                table: "ProjectFiles",
                column: "DocumentTypeId",
                principalTable: "DocumentTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProjectFiles_AbpOrganizationUnits_DepartmentId",
                table: "ProjectFiles");

            migrationBuilder.DropForeignKey(
                name: "FK_ProjectFiles_DisposalMethods_DisposalMethodId",
                table: "ProjectFiles");

            migrationBuilder.DropForeignKey(
                name: "FK_ProjectFiles_DocumentCategories_DocumentCategoryId",
                table: "ProjectFiles");

            migrationBuilder.DropForeignKey(
                name: "FK_ProjectFiles_DocumentTypes_DocumentTypeId",
                table: "ProjectFiles");

            migrationBuilder.DropIndex(
                name: "IX_ProjectFiles_DepartmentId",
                table: "ProjectFiles");

            migrationBuilder.DropIndex(
                name: "IX_ProjectFiles_DisposalMethodId",
                table: "ProjectFiles");

            migrationBuilder.DropIndex(
                name: "IX_ProjectFiles_DocumentCategoryId",
                table: "ProjectFiles");

            migrationBuilder.DropIndex(
                name: "IX_ProjectFiles_DocumentTypeId",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "ApprovalDate",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "DisposalMethodId",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "DocumentCategoryId",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "DocumentCode",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "DocumentTemplateType",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "DocumentTypeId",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "NextReviewDate",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "OrganizationUnitId",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "ProcessOwner",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "Progress",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "Purpose",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "Scope",
                table: "ProjectFiles");

            migrationBuilder.DropColumn(
                name: "Statement",
                table: "ProjectFiles");
        }
    }
}
