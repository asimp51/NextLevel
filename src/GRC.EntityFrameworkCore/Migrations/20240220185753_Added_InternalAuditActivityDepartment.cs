using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_InternalAuditActivityDepartment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                table: "InternalAuditPlans",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "InternalAuditPlans",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "InternalAuditPlans",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FileSize",
                table: "InternalAuditPlans",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IsPlanUpload",
                table: "InternalAuditPlans",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "InternalAuditActivityDepartments",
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
                    OrganizationUnitId = table.Column<long>(nullable: true),
                    InternalAuditActivityId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InternalAuditActivityDepartments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InternalAuditActivityDepartments_InternalAuditActivities_InternalAuditActivityId",
                        column: x => x.InternalAuditActivityId,
                        principalTable: "InternalAuditActivities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InternalAuditActivityDepartments_AbpOrganizationUnits_OrganizationUnitId",
                        column: x => x.OrganizationUnitId,
                        principalTable: "AbpOrganizationUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InternalAuditActivityDepartments_InternalAuditActivityId",
                table: "InternalAuditActivityDepartments",
                column: "InternalAuditActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_InternalAuditActivityDepartments_OrganizationUnitId",
                table: "InternalAuditActivityDepartments",
                column: "OrganizationUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_InternalAuditActivityDepartments_TenantId",
                table: "InternalAuditActivityDepartments",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InternalAuditActivityDepartments");

            migrationBuilder.DropColumn(
                name: "FileExtension",
                table: "InternalAuditPlans");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "InternalAuditPlans");

            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "InternalAuditPlans");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "InternalAuditPlans");

            migrationBuilder.DropColumn(
                name: "IsPlanUpload",
                table: "InternalAuditPlans");
        }
    }
}
