using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addWeightageToTodoAndObjective : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "WeightageProgress",
                table: "Todolists",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "WeightageProgress",
                table: "Objectives",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WeightageProgress",
                table: "Todolists");

            migrationBuilder.DropColumn(
                name: "WeightageProgress",
                table: "Objectives");
        }
    }
}
