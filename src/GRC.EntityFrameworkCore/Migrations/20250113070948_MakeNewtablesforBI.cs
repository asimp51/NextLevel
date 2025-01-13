using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class MakeNewtablesforBI : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BIProcesses_BIDepartments_BIDepartmentId",
                table: "BIProcesses");

            migrationBuilder.DropIndex(
                name: "IX_BIProcesses_BIDepartmentId",
                table: "BIProcesses");

            migrationBuilder.DropColumn(
                name: "BIDepartmentId",
                table: "BIProcesses");

            migrationBuilder.DropColumn(
                name: "Department",
                table: "BIDepartments");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "BIDepartments",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "BIDepartments",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "OrganizationUnitId",
                table: "BIDepartments",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "PrimaryUserId",
                table: "BIDepartments",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "SecondaryUserId",
                table: "BIDepartments",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StaffCount",
                table: "BIDepartments",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Activity",
                table: "BCDependencies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Departments",
                table: "BCDependencies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Vendors",
                table: "BCDependencies",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BIGenerals",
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
                    Description = table.Column<string>(nullable: true),
                    PeakPeriod = table.Column<string>(nullable: true),
                    MinimumLevel = table.Column<string>(nullable: true),
                    PrimaryLocation = table.Column<string>(nullable: true),
                    IsRemoteWorkPosibble = table.Column<int>(nullable: true),
                    Teams = table.Column<string>(nullable: true),
                    FTEMax = table.Column<int>(nullable: true),
                    FTEMin = table.Column<int>(nullable: true),
                    ProcessOwner = table.Column<long>(nullable: true),
                    BIProcessId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BIGenerals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BIGenerals_BIProcesses_BIProcessId",
                        column: x => x.BIProcessId,
                        principalTable: "BIProcesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BIGenerals_AbpUsers_ProcessOwner",
                        column: x => x.ProcessOwner,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BIVendors",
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
                    NondeliveryConsequences = table.Column<string>(nullable: true),
                    SLA = table.Column<int>(nullable: true),
                    BIProcessId = table.Column<int>(nullable: true),
                    VendorId = table.Column<int>(nullable: true),
                    BackUpVendorId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BIVendors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BIVendors_BIProcesses_BIProcessId",
                        column: x => x.BIProcessId,
                        principalTable: "BIProcesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BIVendors_Vendors_BackUpVendorId",
                        column: x => x.BackUpVendorId,
                        principalTable: "Vendors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BIVendors_Vendors_VendorId",
                        column: x => x.VendorId,
                        principalTable: "Vendors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BIDepartments_OrganizationUnitId",
                table: "BIDepartments",
                column: "OrganizationUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_BIDepartments_PrimaryUserId",
                table: "BIDepartments",
                column: "PrimaryUserId");

            migrationBuilder.CreateIndex(
                name: "IX_BIDepartments_SecondaryUserId",
                table: "BIDepartments",
                column: "SecondaryUserId");

            migrationBuilder.CreateIndex(
                name: "IX_BIGenerals_BIProcessId",
                table: "BIGenerals",
                column: "BIProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_BIGenerals_ProcessOwner",
                table: "BIGenerals",
                column: "ProcessOwner");

            migrationBuilder.CreateIndex(
                name: "IX_BIGenerals_TenantId",
                table: "BIGenerals",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_BIVendors_BIProcessId",
                table: "BIVendors",
                column: "BIProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_BIVendors_BackUpVendorId",
                table: "BIVendors",
                column: "BackUpVendorId");

            migrationBuilder.CreateIndex(
                name: "IX_BIVendors_TenantId",
                table: "BIVendors",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_BIVendors_VendorId",
                table: "BIVendors",
                column: "VendorId");

            migrationBuilder.AddForeignKey(
                name: "FK_BIDepartments_AbpOrganizationUnits_OrganizationUnitId",
                table: "BIDepartments",
                column: "OrganizationUnitId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BIDepartments_AbpUsers_PrimaryUserId",
                table: "BIDepartments",
                column: "PrimaryUserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BIDepartments_AbpUsers_SecondaryUserId",
                table: "BIDepartments",
                column: "SecondaryUserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BIDepartments_AbpOrganizationUnits_OrganizationUnitId",
                table: "BIDepartments");

            migrationBuilder.DropForeignKey(
                name: "FK_BIDepartments_AbpUsers_PrimaryUserId",
                table: "BIDepartments");

            migrationBuilder.DropForeignKey(
                name: "FK_BIDepartments_AbpUsers_SecondaryUserId",
                table: "BIDepartments");

            migrationBuilder.DropTable(
                name: "BIGenerals");

            migrationBuilder.DropTable(
                name: "BIVendors");

            migrationBuilder.DropIndex(
                name: "IX_BIDepartments_OrganizationUnitId",
                table: "BIDepartments");

            migrationBuilder.DropIndex(
                name: "IX_BIDepartments_PrimaryUserId",
                table: "BIDepartments");

            migrationBuilder.DropIndex(
                name: "IX_BIDepartments_SecondaryUserId",
                table: "BIDepartments");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "BIDepartments");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "BIDepartments");

            migrationBuilder.DropColumn(
                name: "OrganizationUnitId",
                table: "BIDepartments");

            migrationBuilder.DropColumn(
                name: "PrimaryUserId",
                table: "BIDepartments");

            migrationBuilder.DropColumn(
                name: "SecondaryUserId",
                table: "BIDepartments");

            migrationBuilder.DropColumn(
                name: "StaffCount",
                table: "BIDepartments");

            migrationBuilder.DropColumn(
                name: "Activity",
                table: "BCDependencies");

            migrationBuilder.DropColumn(
                name: "Departments",
                table: "BCDependencies");

            migrationBuilder.DropColumn(
                name: "Vendors",
                table: "BCDependencies");

            migrationBuilder.AddColumn<int>(
                name: "BIDepartmentId",
                table: "BIProcesses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "BIDepartments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BIProcesses_BIDepartmentId",
                table: "BIProcesses",
                column: "BIDepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_BIProcesses_BIDepartments_BIDepartmentId",
                table: "BIProcesses",
                column: "BIDepartmentId",
                principalTable: "BIDepartments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
