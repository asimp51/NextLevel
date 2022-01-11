using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_EnvironmentCondition : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FontIcon",
                table: "IncidentTreatments");

            migrationBuilder.CreateTable(
                name: "EnvironmentConditions",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenantId = table.Column<int>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnvironmentConditions", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EnvironmentConditions_TenantId",
                table: "EnvironmentConditions",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EnvironmentConditions");

            migrationBuilder.AddColumn<string>(
                name: "FontIcon",
                table: "IncidentTreatments",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
