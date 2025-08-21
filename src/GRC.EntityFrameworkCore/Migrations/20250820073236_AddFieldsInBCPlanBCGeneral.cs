using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddFieldsInBCPlanBCGeneral : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DependenciesJson",
                table: "BIGenerals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DownstreamDependenciesJson",
                table: "BIGenerals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpstreamDependenciesJson",
                table: "BIGenerals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                table: "BCPlans",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "BCPlans",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "BCPlans",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FileSize",
                table: "BCPlans",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsAttachment",
                table: "BCPlans",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DependenciesJson",
                table: "BIGenerals");

            migrationBuilder.DropColumn(
                name: "DownstreamDependenciesJson",
                table: "BIGenerals");

            migrationBuilder.DropColumn(
                name: "UpstreamDependenciesJson",
                table: "BIGenerals");

            migrationBuilder.DropColumn(
                name: "FileExtension",
                table: "BCPlans");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "BCPlans");

            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "BCPlans");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "BCPlans");

            migrationBuilder.DropColumn(
                name: "IsAttachment",
                table: "BCPlans");
        }
    }
}
