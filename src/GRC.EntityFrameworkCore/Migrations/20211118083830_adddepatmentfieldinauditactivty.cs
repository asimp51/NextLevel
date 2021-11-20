using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class adddepatmentfieldinauditactivty : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Department",
                table: "InternalAuditActivities",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Department",
                table: "InternalAuditActivities");
        }
    }
}
