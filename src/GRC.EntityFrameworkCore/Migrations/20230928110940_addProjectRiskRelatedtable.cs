using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addProjectRiskRelatedtable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                table: "ProjectTypes");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "ProjectSubTypes");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "ProjectTypes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "ProjectTypes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "ProjectSubTypes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "ProjectSubTypes",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ProjectRisks",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenantId = table.Column<int>(nullable: true),
                    Title = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    ProjectSubTypeId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectRisks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectRisks_ProjectSubTypes_ProjectSubTypeId",
                        column: x => x.ProjectSubTypeId,
                        principalTable: "ProjectSubTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProjectRisks_ProjectSubTypeId",
                table: "ProjectRisks",
                column: "ProjectSubTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectRisks_TenantId",
                table: "ProjectRisks",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProjectRisks");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "ProjectTypes");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "ProjectTypes");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "ProjectSubTypes");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "ProjectSubTypes");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "ProjectTypes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "ProjectSubTypes",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
