using GRC.Inpection;
using GRC.BCM;
using GRC.SalesVisitManager;
using GRC.MOC;
using GRC.KPIManagement;
using GRC.WorkManagement;
using GRC.DocumentControl;
using GRC.Improvement;
using GRC.Common;
using GRC.ObjectiveManagement;
using GRC.MRM;
using System;
using System.Linq;
using Abp.Organizations;
using GRC.Authorization.Roles;
using GRC.MultiTenancy;
using GRC.Authorization.Users;
using GRC.RiskManagement;
using GRC.InternalAudit;
using GRC.QMS.InternalAudit.Question;
using GRC.CAR;
using GRC.Inspection;
using GRC.Inpection;

namespace GRC.EntityHistory
{
    public static class EntityHistoryHelper
    {
        public const string EntityHistoryConfigurationName = "EntityHistory";

        public static readonly Type[] HostSideTrackedTypes =
        {
            typeof(SalesReminder),
            typeof(GRC.Inpection.Inspection),
            typeof(InspectionLocation),
            typeof(InpectionType),
            typeof(ERGateway),
            typeof(KPIReportTemplate),
            typeof(BCExercise),
            typeof(ExerciseType),
            typeof(BCPlan),
            typeof(BCRevoveryStrategy),
            typeof(SalesVisitService),
            typeof(SalesWeeklyPlanItem),
            typeof(SalesVisit),
            typeof(SalesWeeklyPlan),
            typeof(SalesTarget),
            typeof(SalesCompany),
            typeof(SalesService),
            typeof(SalesCompanyType),
            typeof(SalesArea),
            typeof(MOCSubCategory),
            typeof(MOCCategory),
            typeof(ERMAssessment),
            typeof(RiskPostMitigation),
            typeof(RiskConsequence),
            typeof(RiskCause),
            typeof(Dashboard),
            typeof(KPIEntry),
            typeof(KPI),
            typeof(ApplicationReminder),
            typeof(ProjectFileWorkflow),
            typeof(Project),
            typeof(ProjectAssignee),
            typeof(ProjectFile),
            typeof(ProjectTag),
            typeof(ProjectDependency),
            typeof(TaskDependency),
            typeof(TodoAssignee),
            typeof(Risk),
            typeof(RiskActivity),
            typeof(RiskHazard),
            typeof(RiskHazardResponsibilty),
            typeof(RiskMitigation),
            typeof(RiskControl),
            typeof(RiskAppetite),
            typeof(RiskChangeReason),
            typeof(GRC.DocumentControl.DocumentManagement),
            typeof(ImprovementProject),
            typeof(Objective),
            typeof(ApplicationComments),
            typeof(KeyResult),
            typeof(Todolist),
            typeof(InternalAuditSchedule),
            typeof(InternalAuditPlan),
            typeof(InternalAuditActivity),
            typeof(AuditFinding),
            typeof(AuditQuestion),
            typeof(CorrectiveAction),
            typeof(Incident),
            typeof(ManagementReview),
            typeof(OrganizationUnit), typeof(Role), typeof(Tenant)
        };

        public static readonly Type[] TenantSideTrackedTypes =
        {
            typeof(SalesReminder),
            typeof(GRC.Inpection.Inspection),
            typeof(InspectionLocation),
            typeof(InpectionType),
            typeof(ERGateway),
            typeof(KPIReportTemplate),
            typeof(BCExercise),
            typeof(ExerciseType),
            typeof(BCPlan),
            typeof(BCRevoveryStrategy),
            typeof(SalesVisitService),
            typeof(SalesWeeklyPlanItem),
            typeof(SalesVisit),
            typeof(SalesWeeklyPlan),
            typeof(SalesTarget),
            typeof(SalesCompany),
            typeof(SalesService),
            typeof(SalesCompanyType),
            typeof(SalesArea),
            typeof(MOCSubCategory),
            typeof(MOCCategory),
            typeof(ERMAssessment),
            typeof(RiskPostMitigation),
            typeof(RiskConsequence),
            typeof(RiskCause),
            typeof(Dashboard),
            typeof(KPIEntry),
            typeof(KPI),
           typeof(ApplicationReminder),
            typeof(ProjectFileWorkflow),
            typeof(Project),
            typeof(ProjectAssignee),
            typeof(ProjectFile),
            typeof(ProjectTag),
            typeof(ProjectDependency),
            typeof(TaskDependency),
            typeof(TodoAssignee),
            typeof(Risk),
            typeof(RiskActivity),
            typeof(RiskHazard),
            typeof(RiskHazardResponsibilty),
            typeof(RiskMitigation),
            typeof(RiskControl),
            typeof(GRC.DocumentControl.DocumentManagement),
            typeof(ImprovementProject),
            typeof(Objective),
            typeof(ApplicationComments),
            typeof(KeyResult),
            typeof(Todolist),
            typeof(InternalAuditSchedule),
            typeof(InternalAuditPlan),
            typeof(InternalAuditActivity),
            typeof(AuditFinding),
            typeof(AuditQuestion),
            typeof(CorrectiveAction),
            typeof(Incident),
            typeof(ManagementReview),
            typeof(OrganizationUnit), typeof(Role),typeof(User)
        };

        public static readonly Type[] TrackedTypes =
            HostSideTrackedTypes
                .Concat(TenantSideTrackedTypes)
                .GroupBy(type => type.FullName)
                .Select(types => types.First())
                .ToArray();
    }
}