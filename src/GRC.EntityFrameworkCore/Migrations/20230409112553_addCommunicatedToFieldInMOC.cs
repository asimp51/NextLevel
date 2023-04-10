using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addCommunicatedToFieldInMOC : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CreateOrEditRiskIdentificationDto");

            migrationBuilder.AddColumn<string>(
                name: "CommunicatedTo",
                table: "ManagementOfChanges",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CommunicatedTo",
                table: "ManagementOfChanges");

            migrationBuilder.CreateTable(
                name: "CreateOrEditRiskIdentificationDto",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ControlLimit = table.Column<int>(type: "int", nullable: true),
                    ManagementOfChangeId = table.Column<int>(type: "int", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RiskCategoryId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreateOrEditRiskIdentificationDto", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CreateOrEditRiskIdentificationDto_ManagementOfChanges_ManagementOfChangeId",
                        column: x => x.ManagementOfChangeId,
                        principalTable: "ManagementOfChanges",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CreateOrEditRiskIdentificationDto_ManagementOfChangeId",
                table: "CreateOrEditRiskIdentificationDto",
                column: "ManagementOfChangeId");
        }
    }
}
