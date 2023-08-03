using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addRAGfieldinKPI : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ThresholdsEnd",
                table: "KPIs");

            migrationBuilder.DropColumn(
                name: "ThresholdsStart",
                table: "KPIs");

            migrationBuilder.DropColumn(
                name: "Sex",
                table: "AbpTenants");

            migrationBuilder.AddColumn<decimal>(
                name: "RAG01",
                table: "KPIs",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RAG02",
                table: "KPIs",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RAG03",
                table: "KPIs",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RAG04",
                table: "KPIs",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RAG01",
                table: "KPIs");

            migrationBuilder.DropColumn(
                name: "RAG02",
                table: "KPIs");

            migrationBuilder.DropColumn(
                name: "RAG03",
                table: "KPIs");

            migrationBuilder.DropColumn(
                name: "RAG04",
                table: "KPIs");

            migrationBuilder.AddColumn<int>(
                name: "ThresholdsEnd",
                table: "KPIs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ThresholdsStart",
                table: "KPIs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Sex",
                table: "AbpTenants",
                type: "int",
                nullable: true);
        }
    }
}
