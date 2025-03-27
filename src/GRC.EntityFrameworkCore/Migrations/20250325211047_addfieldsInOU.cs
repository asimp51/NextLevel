using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addfieldsInOU : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OrganizationUnitLogo",
                table: "AbpUsers",
                nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "Discriminator",
            //    table: "AbpOrganizationUnits",
            //    nullable: false,
            //    defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LogoFileType",
                table: "AbpOrganizationUnits",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LogoId",
                table: "AbpOrganizationUnits",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Mission",
                table: "AbpOrganizationUnits",
                maxLength: 65536,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QualityPolicy",
                table: "AbpOrganizationUnits",
                maxLength: 65536,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Values",
                table: "AbpOrganizationUnits",
                maxLength: 65536,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Vision",
                table: "AbpOrganizationUnits",
                maxLength: 65536,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OrganizationUnitLogo",
                table: "AbpUsers");

            //migrationBuilder.DropColumn(
            //    name: "Discriminator",
            //    table: "AbpOrganizationUnits");

            migrationBuilder.DropColumn(
                name: "LogoFileType",
                table: "AbpOrganizationUnits");

            migrationBuilder.DropColumn(
                name: "LogoId",
                table: "AbpOrganizationUnits");

            migrationBuilder.DropColumn(
                name: "Mission",
                table: "AbpOrganizationUnits");

            migrationBuilder.DropColumn(
                name: "QualityPolicy",
                table: "AbpOrganizationUnits");

            migrationBuilder.DropColumn(
                name: "Values",
                table: "AbpOrganizationUnits");

            migrationBuilder.DropColumn(
                name: "Vision",
                table: "AbpOrganizationUnits");
        }
    }
}
