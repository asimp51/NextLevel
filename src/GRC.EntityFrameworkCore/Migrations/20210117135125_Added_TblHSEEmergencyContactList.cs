using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_TblHSEEmergencyContactList : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblHSEEmergencyContactLists",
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
                    EmergencyContactListName = table.Column<string>(nullable: false),
                    ContactNumber = table.Column<string>(nullable: false),
                    EmergencyTypeId = table.Column<int>(nullable: false),
                    EmergencyContactCategoryId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblHSEEmergencyContactLists", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblHSEEmergencyContactLists_tblHSEEmergencyContactCategories~",
                        column: x => x.EmergencyContactCategoryId,
                        principalTable: "tblHSEEmergencyContactCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblHSEEmergencyContactLists_tblHSEEmergencyTypes_EmergencyTy~",
                        column: x => x.EmergencyTypeId,
                        principalTable: "tblHSEEmergencyTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblHSEEmergencyContactLists_EmergencyContactCategoryId",
                table: "tblHSEEmergencyContactLists",
                column: "EmergencyContactCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_tblHSEEmergencyContactLists_EmergencyTypeId",
                table: "tblHSEEmergencyContactLists",
                column: "EmergencyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_tblHSEEmergencyContactLists_TenantId",
                table: "tblHSEEmergencyContactLists",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblHSEEmergencyContactLists");
        }
    }
}
