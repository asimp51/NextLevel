using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_ManagementOfChange : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ManagementOfChanges",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationTime = table.Column<DateTime>(nullable: false),
                    CreatorUserId = table.Column<long>(nullable: true),
                    LastModificationTime = table.Column<DateTime>(nullable: true),
                    LastModifierUserId = table.Column<long>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeleterUserId = table.Column<long>(nullable: true),
                    DeletionTime = table.Column<DateTime>(nullable: true),
                    TenantId = table.Column<int>(nullable: true),
                    ChangeType = table.Column<int>(nullable: true),
                    ChangeSource = table.Column<int>(nullable: true),
                    OtherChange = table.Column<string>(nullable: true),
                    OtherSource = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    IsRisk = table.Column<int>(nullable: true),
                    ModuleId = table.Column<int>(nullable: true),
                    ModuleName = table.Column<string>(nullable: true),
                    RecordId = table.Column<int>(nullable: true),
                    IsApproved = table.Column<int>(nullable: true),
                    Signature = table.Column<string>(nullable: true),
                    IsImplemented = table.Column<int>(nullable: true),
                    ImplementationDate = table.Column<DateTime>(nullable: true),
                    ImplementeeSignature = table.Column<string>(nullable: true),
                    OrganizationUnitId = table.Column<long>(nullable: true),
                    AssignedToId = table.Column<long>(nullable: true),
                    ImplementedById = table.Column<long>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ManagementOfChanges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ManagementOfChanges_AbpUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ManagementOfChanges_AbpUsers_ImplementedById",
                        column: x => x.ImplementedById,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ManagementOfChanges_AbpOrganizationUnits_OrganizationUnitId",
                        column: x => x.OrganizationUnitId,
                        principalTable: "AbpOrganizationUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ManagementOfChanges_AssignedToId",
                table: "ManagementOfChanges",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_ManagementOfChanges_ImplementedById",
                table: "ManagementOfChanges",
                column: "ImplementedById");

            migrationBuilder.CreateIndex(
                name: "IX_ManagementOfChanges_OrganizationUnitId",
                table: "ManagementOfChanges",
                column: "OrganizationUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_ManagementOfChanges_TenantId",
                table: "ManagementOfChanges",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ManagementOfChanges");
        }
    }
}
