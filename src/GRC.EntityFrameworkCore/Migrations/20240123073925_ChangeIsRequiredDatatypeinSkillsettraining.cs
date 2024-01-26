using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class ChangeIsRequiredDatatypeinSkillsettraining : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "IsRequired",
                table: "SkillSetTrainings",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "IsRequired",
                table: "SkillSetTrainings",
                type: "bit",
                nullable: false,
                oldClrType: typeof(int));
        }
    }
}
