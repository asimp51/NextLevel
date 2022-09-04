using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddOUInUser : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_Incidents_IncidentCategories_IncidentCategoryId",
            //    table: "Incidents");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_Incidents_IncidentSubCategories_IncidentSubCategoryId",
            //    table: "Incidents");

            //migrationBuilder.DropIndex(
            //    name: "IX_Incidents_IncidentCategoryId",
            //    table: "Incidents");

            //migrationBuilder.DropIndex(
            //    name: "IX_Incidents_IncidentSubCategoryId",
            //    table: "Incidents");

            migrationBuilder.AddColumn<int>(
                name: "OrganizationUnitId",
                table: "AbpUsers",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OrganizationUnitId",
                table: "AbpUsers");

            //migrationBuilder.CreateIndex(
            //    name: "IX_Incidents_IncidentCategoryId",
            //    table: "Incidents",
            //    column: "IncidentCategoryId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_Incidents_IncidentSubCategoryId",
            //    table: "Incidents",
            //    column: "IncidentSubCategoryId");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_Incidents_IncidentCategories_IncidentCategoryId",
            //    table: "Incidents",
            //    column: "IncidentCategoryId",
            //    principalTable: "IncidentCategories",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Restrict);

            //migrationBuilder.AddForeignKey(
            //    name: "FK_Incidents_IncidentSubCategories_IncidentSubCategoryId",
            //    table: "Incidents",
            //    column: "IncidentSubCategoryId",
            //    principalTable: "IncidentSubCategories",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Restrict);
        }
    }
}
