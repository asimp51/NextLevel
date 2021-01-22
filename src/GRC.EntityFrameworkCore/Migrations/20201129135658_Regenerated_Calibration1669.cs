using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Regenerated_Calibration1669 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentLocation",
                table: "Calibrations");

            migrationBuilder.DropColumn(
                name: "DateReceived",
                table: "Calibrations");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Calibrations");

            migrationBuilder.DropColumn(
                name: "Manufacturer",
                table: "Calibrations");

            migrationBuilder.DropColumn(
                name: "ManufacturerSerial",
                table: "Calibrations");

            migrationBuilder.DropColumn(
                name: "ModelNo",
                table: "Calibrations");

            migrationBuilder.AddColumn<int>(
                name: "EquipmentId",
                table: "Calibrations",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Calibrations_EquipmentId",
                table: "Calibrations",
                column: "EquipmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Calibrations_Equipments_EquipmentId",
                table: "Calibrations",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Calibrations_Equipments_EquipmentId",
                table: "Calibrations");

            migrationBuilder.DropIndex(
                name: "IX_Calibrations_EquipmentId",
                table: "Calibrations");

            migrationBuilder.DropColumn(
                name: "EquipmentId",
                table: "Calibrations");

            migrationBuilder.AddColumn<long>(
                name: "CurrentLocation",
                table: "Calibrations",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateReceived",
                table: "Calibrations",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Calibrations",
                type: "longtext CHARACTER SET utf8mb4",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Manufacturer",
                table: "Calibrations",
                type: "longtext CHARACTER SET utf8mb4",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManufacturerSerial",
                table: "Calibrations",
                type: "longtext CHARACTER SET utf8mb4",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModelNo",
                table: "Calibrations",
                type: "longtext CHARACTER SET utf8mb4",
                nullable: true);
        }
    }
}
