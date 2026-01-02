using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class AddOrganizationfieldInERGatewayandQuestionRiskType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "JsonQuestions",
                table: "RiskTypes",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ERJsonQuestion",
                table: "RiskHazards",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ERJsonQuestionLevel1",
                table: "RiskHazards",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ERJsonQuestionLevel2",
                table: "RiskHazards",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsEREsclate",
                table: "RiskHazards",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<long>(
                name: "OrganizationUnitId",
                table: "ERGatewaies",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ERGatewaies_OrganizationUnitId",
                table: "ERGatewaies",
                column: "OrganizationUnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_ERGatewaies_AbpOrganizationUnits_OrganizationUnitId",
                table: "ERGatewaies",
                column: "OrganizationUnitId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ERGatewaies_AbpOrganizationUnits_OrganizationUnitId",
                table: "ERGatewaies");

            migrationBuilder.DropIndex(
                name: "IX_ERGatewaies_OrganizationUnitId",
                table: "ERGatewaies");

            migrationBuilder.DropColumn(
                name: "JsonQuestions",
                table: "RiskTypes");

            migrationBuilder.DropColumn(
                name: "ERJsonQuestion",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "ERJsonQuestionLevel1",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "ERJsonQuestionLevel2",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "IsEREsclate",
                table: "RiskHazards");

            migrationBuilder.DropColumn(
                name: "OrganizationUnitId",
                table: "ERGatewaies");
        }
    }
}
