using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class ParentOrganizationUnitIdInUser : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "ParentOrganizationUnitId",
                table: "AbpUsers",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ParentOrganizationUnitId",
                table: "AbpUsers");
        }
    }
}
