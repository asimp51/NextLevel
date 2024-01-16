using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_TrainingRegister : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TrainingRegisters",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenantId = table.Column<int>(nullable: true),
                    Type = table.Column<int>(nullable: true),
                    TrainerInfo = table.Column<string>(nullable: true),
                    StartDate = table.Column<DateTime>(nullable: true),
                    EndDate = table.Column<DateTime>(nullable: true),
                    Location = table.Column<string>(nullable: true),
                    Expiry = table.Column<DateTime>(nullable: false),
                    RenewalFrequency = table.Column<string>(nullable: true),
                    Notes = table.Column<string>(nullable: true),
                    BookingDate = table.Column<DateTime>(nullable: true),
                    TrainingProvider = table.Column<string>(nullable: true),
                    TrainingId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingRegisters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrainingRegisters_Trainings_TrainingId",
                        column: x => x.TrainingId,
                        principalTable: "Trainings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TrainingRegisters_TenantId",
                table: "TrainingRegisters",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingRegisters_TrainingId",
                table: "TrainingRegisters",
                column: "TrainingId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TrainingRegisters");
        }
    }
}
