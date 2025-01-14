using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddDepaendacyFieldinyoGeneral : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Departments",
                table: "BCDependencies");

            migrationBuilder.AddColumn<string>(
                name: "Activity",
                table: "BIGenerals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Comments",
                table: "BIGenerals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DActivity",
                table: "BIGenerals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DComments",
                table: "BIGenerals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DNDepartments",
                table: "BIGenerals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DependencyDescription",
                table: "BIGenerals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DependencyType",
                table: "BIGenerals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EActivity",
                table: "BIGenerals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EComments",
                table: "BIGenerals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Processes",
                table: "BIGenerals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UActivity",
                table: "BIGenerals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UComments",
                table: "BIGenerals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpDepartments",
                table: "BIGenerals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Vendors",
                table: "BIGenerals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DActivity",
                table: "BCDependencies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DComments",
                table: "BCDependencies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DNDepartments",
                table: "BCDependencies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EActivity",
                table: "BCDependencies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EComments",
                table: "BCDependencies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UActivity",
                table: "BCDependencies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UComments",
                table: "BCDependencies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpDepartments",
                table: "BCDependencies",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Activity",
                table: "BIGenerals");

            migrationBuilder.DropColumn(
                name: "Comments",
                table: "BIGenerals");

            migrationBuilder.DropColumn(
                name: "DActivity",
                table: "BIGenerals");

            migrationBuilder.DropColumn(
                name: "DComments",
                table: "BIGenerals");

            migrationBuilder.DropColumn(
                name: "DNDepartments",
                table: "BIGenerals");

            migrationBuilder.DropColumn(
                name: "DependencyDescription",
                table: "BIGenerals");

            migrationBuilder.DropColumn(
                name: "DependencyType",
                table: "BIGenerals");

            migrationBuilder.DropColumn(
                name: "EActivity",
                table: "BIGenerals");

            migrationBuilder.DropColumn(
                name: "EComments",
                table: "BIGenerals");

            migrationBuilder.DropColumn(
                name: "Processes",
                table: "BIGenerals");

            migrationBuilder.DropColumn(
                name: "UActivity",
                table: "BIGenerals");

            migrationBuilder.DropColumn(
                name: "UComments",
                table: "BIGenerals");

            migrationBuilder.DropColumn(
                name: "UpDepartments",
                table: "BIGenerals");

            migrationBuilder.DropColumn(
                name: "Vendors",
                table: "BIGenerals");

            migrationBuilder.DropColumn(
                name: "DActivity",
                table: "BCDependencies");

            migrationBuilder.DropColumn(
                name: "DComments",
                table: "BCDependencies");

            migrationBuilder.DropColumn(
                name: "DNDepartments",
                table: "BCDependencies");

            migrationBuilder.DropColumn(
                name: "EActivity",
                table: "BCDependencies");

            migrationBuilder.DropColumn(
                name: "EComments",
                table: "BCDependencies");

            migrationBuilder.DropColumn(
                name: "UActivity",
                table: "BCDependencies");

            migrationBuilder.DropColumn(
                name: "UComments",
                table: "BCDependencies");

            migrationBuilder.DropColumn(
                name: "UpDepartments",
                table: "BCDependencies");

            migrationBuilder.AddColumn<string>(
                name: "Departments",
                table: "BCDependencies",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
