using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_DocumentManagement8870 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "DocumentTypeId",
                table: "DocumentManagements",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "DocumentCategoryId",
                table: "DocumentManagements",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<long>(
                name: "DepartmentId",
                table: "DocumentManagements",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<long>(
                name: "Author",
                table: "DocumentManagements",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<long>(
                name: "Approver",
                table: "DocumentManagements",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<int>(
                name: "DisposalMethodId",
                table: "DocumentManagements",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DocumentManagements_Approver",
                table: "DocumentManagements",
                column: "Approver");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentManagements_Author",
                table: "DocumentManagements",
                column: "Author");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentManagements_DepartmentId",
                table: "DocumentManagements",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentManagements_DisposalMethodId",
                table: "DocumentManagements",
                column: "DisposalMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentManagements_DocumentCategoryId",
                table: "DocumentManagements",
                column: "DocumentCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentManagements_DocumentTypeId",
                table: "DocumentManagements",
                column: "DocumentTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentManagements_AbpUsers_Approver",
                table: "DocumentManagements",
                column: "Approver",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentManagements_AbpUsers_Author",
                table: "DocumentManagements",
                column: "Author",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentManagements_AbpOrganizationUnits_DepartmentId",
                table: "DocumentManagements",
                column: "DepartmentId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentManagements_DisposalMethods_DisposalMethodId",
                table: "DocumentManagements",
                column: "DisposalMethodId",
                principalTable: "DisposalMethods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentManagements_DocumentCategories_DocumentCategoryId",
                table: "DocumentManagements",
                column: "DocumentCategoryId",
                principalTable: "DocumentCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentManagements_DocumentTypes_DocumentTypeId",
                table: "DocumentManagements",
                column: "DocumentTypeId",
                principalTable: "DocumentTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DocumentManagements_AbpUsers_Approver",
                table: "DocumentManagements");

            migrationBuilder.DropForeignKey(
                name: "FK_DocumentManagements_AbpUsers_Author",
                table: "DocumentManagements");

            migrationBuilder.DropForeignKey(
                name: "FK_DocumentManagements_AbpOrganizationUnits_DepartmentId",
                table: "DocumentManagements");

            migrationBuilder.DropForeignKey(
                name: "FK_DocumentManagements_DisposalMethods_DisposalMethodId",
                table: "DocumentManagements");

            migrationBuilder.DropForeignKey(
                name: "FK_DocumentManagements_DocumentCategories_DocumentCategoryId",
                table: "DocumentManagements");

            migrationBuilder.DropForeignKey(
                name: "FK_DocumentManagements_DocumentTypes_DocumentTypeId",
                table: "DocumentManagements");

            migrationBuilder.DropIndex(
                name: "IX_DocumentManagements_Approver",
                table: "DocumentManagements");

            migrationBuilder.DropIndex(
                name: "IX_DocumentManagements_Author",
                table: "DocumentManagements");

            migrationBuilder.DropIndex(
                name: "IX_DocumentManagements_DepartmentId",
                table: "DocumentManagements");

            migrationBuilder.DropIndex(
                name: "IX_DocumentManagements_DisposalMethodId",
                table: "DocumentManagements");

            migrationBuilder.DropIndex(
                name: "IX_DocumentManagements_DocumentCategoryId",
                table: "DocumentManagements");

            migrationBuilder.DropIndex(
                name: "IX_DocumentManagements_DocumentTypeId",
                table: "DocumentManagements");

            migrationBuilder.DropColumn(
                name: "DisposalMethodId",
                table: "DocumentManagements");

            migrationBuilder.AlterColumn<int>(
                name: "DocumentTypeId",
                table: "DocumentManagements",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DocumentCategoryId",
                table: "DocumentManagements",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "DepartmentId",
                table: "DocumentManagements",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "Author",
                table: "DocumentManagements",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "Approver",
                table: "DocumentManagements",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldNullable: true);
        }
    }
}
