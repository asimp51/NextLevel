using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_SalesCompany : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SalesCompanies",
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
                    Name = table.Column<string>(nullable: false),
                    Address = table.Column<string>(nullable: true),
                    ContactPerson = table.Column<string>(nullable: true),
                    Designation = table.Column<string>(nullable: true),
                    Phone = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    InterestLevel = table.Column<int>(nullable: true),
                    Latitude = table.Column<double>(nullable: true),
                    Longitude = table.Column<double>(nullable: true),
                    LastVisitDate = table.Column<DateTime>(nullable: true),
                    Notes = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    SalesAreaId = table.Column<int>(nullable: true),
                    SalesCompanyTypeId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesCompanies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalesCompanies_SalesAreas_SalesAreaId",
                        column: x => x.SalesAreaId,
                        principalTable: "SalesAreas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesCompanies_SalesCompanyTypes_SalesCompanyTypeId",
                        column: x => x.SalesCompanyTypeId,
                        principalTable: "SalesCompanyTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SalesCompanies_SalesAreaId",
                table: "SalesCompanies",
                column: "SalesAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesCompanies_SalesCompanyTypeId",
                table: "SalesCompanies",
                column: "SalesCompanyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesCompanies_TenantId",
                table: "SalesCompanies",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SalesCompanies");
        }
    }
}
