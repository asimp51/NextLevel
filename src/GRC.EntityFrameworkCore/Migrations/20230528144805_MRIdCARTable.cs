using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class MRIdCARTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "MRId",
                table: "CorrectiveActions",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MRId",
                table: "CorrectiveActions");
        }
    }
}
