using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addmoreJsonfieldinExercise : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SaveJsonFields",
                table: "BCExercises",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TemplateJsonFields",
                table: "BCExercises",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SaveJsonFields",
                table: "BCExercises");

            migrationBuilder.DropColumn(
                name: "TemplateJsonFields",
                table: "BCExercises");
        }
    }
}
