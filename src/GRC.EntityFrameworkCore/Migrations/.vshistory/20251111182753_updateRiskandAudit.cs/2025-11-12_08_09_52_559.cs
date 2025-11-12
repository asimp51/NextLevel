//using Microsoft.EntityFrameworkCore.Migrations;

//namespace GRC.Migrations
//{
//    public partial class updateRiskandAudit : Migration
//    {
//        protected override void Up(MigrationBuilder migrationBuilder)
//        {
//            migrationBuilder.DropIndex(
//                name: "IX_LTAuditTypes_TenantId",
//                table: "LTAuditTypes");

//            migrationBuilder.DropColumn(
//                name: "TenantId",
//                table: "LTAuditTypes");
//        }

//        protected override void Down(MigrationBuilder migrationBuilder)
//        {
//            migrationBuilder.AddColumn<int>(
//                name: "TenantId",
//                table: "LTAuditTypes",
//                type: "int",
//                nullable: true);

//            migrationBuilder.CreateIndex(
//                name: "IX_LTAuditTypes_TenantId",
//                table: "LTAuditTypes",
//                column: "TenantId");
//        }
//    }
//}
