using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_Calibration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Calibrations",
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
                    Description = table.Column<string>(nullable: true),
                    ModelNo = table.Column<string>(nullable: true),
                    Manufacturer = table.Column<string>(nullable: true),
                    ManufacturerSerial = table.Column<string>(nullable: true),
                    DateReceived = table.Column<DateTime>(nullable: false),
                    CurrentLocation = table.Column<long>(nullable: false),
                    UsageFrequency = table.Column<int>(nullable: false),
                    CalibrationFrequency = table.Column<string>(nullable: true),
                    CalibrationMethod = table.Column<string>(nullable: true),
                    VerificationDate = table.Column<DateTime>(nullable: false),
                    VerificationDoneBy = table.Column<long>(nullable: false),
                    Result = table.Column<int>(nullable: false),
                    CurrentStatus = table.Column<int>(nullable: false),
                    Comments = table.Column<string>(nullable: true),
                    NextCalibrationDate = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Calibrations", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Calibrations_TenantId",
                table: "Calibrations",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Calibrations");
        }
    }
}
