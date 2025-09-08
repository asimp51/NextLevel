using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addResourceFieldsInBCPlan : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BCPRoleIds",
                table: "BCPlans",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BIProcessIds",
                table: "BCPlans",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BackUBCPRoleIds",
                table: "BCPlans",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DependencyJson",
                table: "BCPlans",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TeamsIds",
                table: "BCPlans",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UserId",
                table: "BCPlans",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VendorsIds",
                table: "BCPlans",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BCPRoleIds",
                table: "BCPlans");

            migrationBuilder.DropColumn(
                name: "BIProcessIds",
                table: "BCPlans");

            migrationBuilder.DropColumn(
                name: "BackUBCPRoleIds",
                table: "BCPlans");

            migrationBuilder.DropColumn(
                name: "DependencyJson",
                table: "BCPlans");

            migrationBuilder.DropColumn(
                name: "TeamsIds",
                table: "BCPlans");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "BCPlans");

            migrationBuilder.DropColumn(
                name: "VendorsIds",
                table: "BCPlans");
        }
    }
}
