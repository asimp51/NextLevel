using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_ManagementReview5082 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ManagementReviews_AbpOrganizationUnits_DepartmentId",
                table: "ManagementReviews");

            migrationBuilder.DropIndex(
                name: "IX_ManagementReviews_DepartmentId",
                table: "ManagementReviews");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "ManagementReviews");

            migrationBuilder.AddColumn<long>(
                name: "OrganizationUnitId",
                table: "ManagementReviews",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ManagementReviews_OrganizationUnitId",
                table: "ManagementReviews",
                column: "OrganizationUnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_ManagementReviews_AbpOrganizationUnits_OrganizationUnitId",
                table: "ManagementReviews",
                column: "OrganizationUnitId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ManagementReviews_AbpOrganizationUnits_OrganizationUnitId",
                table: "ManagementReviews");

            migrationBuilder.DropIndex(
                name: "IX_ManagementReviews_OrganizationUnitId",
                table: "ManagementReviews");

            migrationBuilder.DropColumn(
                name: "OrganizationUnitId",
                table: "ManagementReviews");

            migrationBuilder.AddColumn<long>(
                name: "DepartmentId",
                table: "ManagementReviews",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ManagementReviews_DepartmentId",
                table: "ManagementReviews",
                column: "DepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_ManagementReviews_AbpOrganizationUnits_DepartmentId",
                table: "ManagementReviews",
                column: "DepartmentId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
