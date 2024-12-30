using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddBIMatrixTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCMatrixes",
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
                    Title = table.Column<string>(nullable: false),
                    JsonData = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCMatrixes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BIProcesses",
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
                    Title = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BIProcesses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BusinessImpacts",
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
                    Title = table.Column<string>(nullable: false),
                    NextReviewDate = table.Column<DateTime>(nullable: true),
                    Methodology = table.Column<string>(nullable: true),
                    Purpose = table.Column<string>(nullable: true),
                    Steps = table.Column<string>(nullable: true),
                    OrganizationUnits = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessImpacts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BIDepartments",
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
                    Department = table.Column<string>(nullable: true),
                    BusinessImpactId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BIDepartments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BIDepartments_BusinessImpacts_BusinessImpactId",
                        column: x => x.BusinessImpactId,
                        principalTable: "BusinessImpacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCMatrixes_TenantId",
                table: "BCMatrixes",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_BIDepartments_BusinessImpactId",
                table: "BIDepartments",
                column: "BusinessImpactId");

            migrationBuilder.CreateIndex(
                name: "IX_BIDepartments_TenantId",
                table: "BIDepartments",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_BIProcesses_TenantId",
                table: "BIProcesses",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessImpacts_TenantId",
                table: "BusinessImpacts",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCMatrixes");

            migrationBuilder.DropTable(
                name: "BIDepartments");

            migrationBuilder.DropTable(
                name: "BIProcesses");

            migrationBuilder.DropTable(
                name: "BusinessImpacts");
        }
    }
}
