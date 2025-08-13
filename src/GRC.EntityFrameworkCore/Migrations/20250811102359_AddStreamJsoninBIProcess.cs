using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddStreamJsoninBIProcess : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "DataValue",
                table: "KPIEntries",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<string>(
                name: "DownstreamDependenciesJson",
                table: "BIProcesses",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpstreamDependenciesJson",
                table: "BIProcesses",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DownstreamDependenciesJson",
                table: "BIProcesses");

            migrationBuilder.DropColumn(
                name: "UpstreamDependenciesJson",
                table: "BIProcesses");

            migrationBuilder.AlterColumn<decimal>(
                name: "DataValue",
                table: "KPIEntries",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldNullable: true);
        }
    }
}
