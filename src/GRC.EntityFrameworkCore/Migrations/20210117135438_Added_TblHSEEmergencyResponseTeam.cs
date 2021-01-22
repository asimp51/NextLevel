using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_TblHSEEmergencyResponseTeam : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblHSEEmergencyResponseTeams",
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
                    Name = table.Column<string>(nullable: false),
                    ContactNumber = table.Column<string>(nullable: false),
                    AssignedResponsibilities = table.Column<string>(nullable: false),
                    EmergencyTypeId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblHSEEmergencyResponseTeams", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblHSEEmergencyResponseTeams_tblHSEEmergencyTypes_EmergencyT~",
                        column: x => x.EmergencyTypeId,
                        principalTable: "tblHSEEmergencyTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblHSEEmergencyResponseTeams_EmergencyTypeId",
                table: "tblHSEEmergencyResponseTeams",
                column: "EmergencyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_tblHSEEmergencyResponseTeams_TenantId",
                table: "tblHSEEmergencyResponseTeams",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblHSEEmergencyResponseTeams");
        }
    }
}
