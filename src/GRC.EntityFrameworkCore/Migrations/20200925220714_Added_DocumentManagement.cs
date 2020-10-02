using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_DocumentManagement : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DocumentManagements",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    CreationTime = table.Column<DateTime>(nullable: false),
                    CreatorUserId = table.Column<long>(nullable: true),
                    LastModificationTime = table.Column<DateTime>(nullable: true),
                    LastModifierUserId = table.Column<long>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeleterUserId = table.Column<long>(nullable: true),
                    DeletionTime = table.Column<DateTime>(nullable: true),
                    TenantId = table.Column<int>(nullable: true),
                    DocumentTypeId = table.Column<int>(nullable: false),
                    DocumentName = table.Column<string>(nullable: true),
                    DocumentCategoryId = table.Column<int>(nullable: false),
                    DepartmentId = table.Column<long>(nullable: false),
                    Author = table.Column<long>(nullable: false),
                    Reviewer = table.Column<long>(nullable: false),
                    Approver = table.Column<long>(nullable: false),
                    DocumentFreeStyle = table.Column<string>(maxLength: 65000, nullable: true),
                    FilePath = table.Column<string>(nullable: true),
                    RecordLocation = table.Column<string>(nullable: true),
                    Retention = table.Column<DateTime>(nullable: false),
                    MediaTypeId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentManagements", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DocumentManagements_TenantId",
                table: "DocumentManagements",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DocumentManagements");
        }
    }
}
