using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class addFullauditedinAllAuditTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "InternalAuditScheduleDepartmentses",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "InternalAuditScheduleDepartmentses",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "InternalAuditScheduleDepartmentses",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "InternalAuditScheduleDepartmentses",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "InternalAuditScheduleAuditCriteriases",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "InternalAuditScheduleAuditCriteriases",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "InternalAuditScheduleAuditCriteriases",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "InternalAuditScheduleAuditCriteriases",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "InternalAuditPlanChecklists",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "InternalAuditPlanChecklists",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "InternalAuditPlanChecklists",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "InternalAuditPlanChecklists",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "InternalAuditPlanChecklists",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "InternalAuditPlanAuditTeams",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "CreatorUserId",
                table: "InternalAuditPlanAuditTeams",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "InternalAuditPlanAuditTeams",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "InternalAuditPlanAuditTeams",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "InternalAuditPlanAuditTeams",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "InternalAuditPlanAuditTeams",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "InternalAuditPlanAuditTeams",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "InternalAuditPlanAuditTeams",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "InternalAuditPlanAuditors",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "CreatorUserId",
                table: "InternalAuditPlanAuditors",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "InternalAuditPlanAuditors",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "InternalAuditPlanAuditors",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "InternalAuditPlanAuditors",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "InternalAuditPlanAuditors",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "InternalAuditPlanAuditors",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "InternalAuditPlanAuditors",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "InternalAuditActivityDepartments",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "CreatorUserId",
                table: "InternalAuditActivityDepartments",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "InternalAuditActivityDepartments",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "InternalAuditActivityDepartments",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "InternalAuditActivityDepartments",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "InternalAuditActivityDepartments",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "InternalAuditActivityDepartments",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "InternalAuditActivityDepartments",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "InternalAuditActivityAuditTeams",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "CreatorUserId",
                table: "InternalAuditActivityAuditTeams",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "InternalAuditActivityAuditTeams",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "InternalAuditActivityAuditTeams",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "InternalAuditActivityAuditTeams",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "InternalAuditActivityAuditTeams",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "InternalAuditActivityAuditTeams",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "InternalAuditActivityAuditTeams",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "InternalAuditActivityAuditors",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "CreatorUserId",
                table: "InternalAuditActivityAuditors",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "InternalAuditActivityAuditors",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "InternalAuditActivityAuditors",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "InternalAuditActivityAuditors",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "InternalAuditActivityAuditors",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "InternalAuditActivityAuditors",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "InternalAuditActivityAuditors",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "InternalAuditActivities",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "InternalAuditActivities",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "InternalAuditActivities",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "ChecklistSubClauses",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "ChecklistSubClauses",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ChecklistSubClauses",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "ChecklistQuestions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "ChecklistQuestions",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ChecklistQuestions",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "ChecklistQuestionOrganizationProcesses",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "CreatorUserId",
                table: "ChecklistQuestionOrganizationProcesses",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "ChecklistQuestionOrganizationProcesses",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "ChecklistQuestionOrganizationProcesses",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ChecklistQuestionOrganizationProcesses",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "ChecklistQuestionOrganizationProcesses",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "ChecklistQuestionOrganizationProcesses",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "AuditQuestions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "AuditQuestions",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "AuditQuestions",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "InternalAuditScheduleDepartmentses");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "InternalAuditScheduleDepartmentses");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "InternalAuditScheduleDepartmentses");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "InternalAuditScheduleDepartmentses");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "InternalAuditScheduleAuditCriteriases");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "InternalAuditScheduleAuditCriteriases");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "InternalAuditScheduleAuditCriteriases");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "InternalAuditScheduleAuditCriteriases");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "InternalAuditPlanChecklists");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "InternalAuditPlanChecklists");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "InternalAuditPlanChecklists");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "InternalAuditPlanChecklists");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "InternalAuditPlanChecklists");

            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "InternalAuditPlanAuditTeams");

            migrationBuilder.DropColumn(
                name: "CreatorUserId",
                table: "InternalAuditPlanAuditTeams");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "InternalAuditPlanAuditTeams");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "InternalAuditPlanAuditTeams");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "InternalAuditPlanAuditTeams");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "InternalAuditPlanAuditTeams");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "InternalAuditPlanAuditTeams");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "InternalAuditPlanAuditTeams");

            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "InternalAuditPlanAuditors");

            migrationBuilder.DropColumn(
                name: "CreatorUserId",
                table: "InternalAuditPlanAuditors");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "InternalAuditPlanAuditors");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "InternalAuditPlanAuditors");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "InternalAuditPlanAuditors");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "InternalAuditPlanAuditors");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "InternalAuditPlanAuditors");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "InternalAuditPlanAuditors");

            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "InternalAuditActivityDepartments");

            migrationBuilder.DropColumn(
                name: "CreatorUserId",
                table: "InternalAuditActivityDepartments");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "InternalAuditActivityDepartments");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "InternalAuditActivityDepartments");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "InternalAuditActivityDepartments");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "InternalAuditActivityDepartments");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "InternalAuditActivityDepartments");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "InternalAuditActivityDepartments");

            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "InternalAuditActivityAuditTeams");

            migrationBuilder.DropColumn(
                name: "CreatorUserId",
                table: "InternalAuditActivityAuditTeams");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "InternalAuditActivityAuditTeams");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "InternalAuditActivityAuditTeams");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "InternalAuditActivityAuditTeams");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "InternalAuditActivityAuditTeams");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "InternalAuditActivityAuditTeams");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "InternalAuditActivityAuditTeams");

            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "InternalAuditActivityAuditors");

            migrationBuilder.DropColumn(
                name: "CreatorUserId",
                table: "InternalAuditActivityAuditors");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "InternalAuditActivityAuditors");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "InternalAuditActivityAuditors");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "InternalAuditActivityAuditors");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "InternalAuditActivityAuditors");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "InternalAuditActivityAuditors");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "InternalAuditActivityAuditors");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "InternalAuditActivities");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "InternalAuditActivities");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "InternalAuditActivities");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "ChecklistSubClauses");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "ChecklistSubClauses");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ChecklistSubClauses");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "ChecklistQuestions");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "ChecklistQuestions");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ChecklistQuestions");

            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "ChecklistQuestionOrganizationProcesses");

            migrationBuilder.DropColumn(
                name: "CreatorUserId",
                table: "ChecklistQuestionOrganizationProcesses");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "ChecklistQuestionOrganizationProcesses");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "ChecklistQuestionOrganizationProcesses");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ChecklistQuestionOrganizationProcesses");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "ChecklistQuestionOrganizationProcesses");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "ChecklistQuestionOrganizationProcesses");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "AuditQuestions");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "AuditQuestions");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "AuditQuestions");
        }
    }
}
