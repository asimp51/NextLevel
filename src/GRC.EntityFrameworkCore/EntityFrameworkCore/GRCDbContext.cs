using GRC.SalesVisitManager;
using GRC.BCM;
using GRC.TrainingManagement;
using GRC.KPIManagement;
using GRC.WorkManagement;
using GRC.Analytics;
using GRC.Inpection;
using GRC.HSE;
using GRC.MOC;
using GRC.CAR;
using GRC.Test;
using GRC.RiskManagement;
using GRC.Improvement;
using GRC.Common;
using GRC.Lookups;
using GRC.QMS.InternalAudit.Question;
using GRC.Inspection;
using GRC.QMS.App.InternalAudit;
using GRC.ISMS.App.Asset;
using GRC.QMS.Master.Operations;
using GRC.QMS.Master.OrganizationContext;
using GRC.QMS.Master.DocumentControl;
using GRC.QMS.Master.Audit;
using GRC.HSE.Master.Planning;
using GRC.HSE.Master.WasteManagement;
using GRC.HSE.Master.Operations;
using GRC.HSE.Operations;
using GRC.FSMS.Master.Planning;
using GRC.FSMS.Master.PRP.Monitoring.Cleaning;
using GRC.FSMS.Master.PRP.Monitoring;
using GRC.FSMS.Master.PRP;
using GRC.FSMS.Master.Recal;
using GRC.ISMS.Master;
using GRC.ISMS;
using GRC.OrganizationContext;
using GRC.CalibrationManagement;
using GRC.ObjectiveManagement;
using GRC.DocumentControl;
using GRC.InternalAudit;
using GRC.MRM;
using GRC.LookUps;
using Abp.IdentityServer4;
using Abp.Organizations;
using Abp.Zero.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GRC.Authorization.Delegation;
using GRC.Authorization.Roles;
using GRC.Authorization.Users;
using GRC.Chat;
using GRC.Editions;
using GRC.Friendships;
using GRC.MultiTenancy;
using GRC.MultiTenancy.Accounting;
using GRC.MultiTenancy.Payments;
using GRC.Storage;

using static Abp.Zero.Configuration.AbpZeroSettingNames;
using GRC.Organizations;
using Abp.Runtime.Session;
using System.Linq;
using System;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Linq.Expressions;
using System.Text.Json;

namespace GRC.EntityFrameworkCore
{
    public class GRCDbContext : AbpZeroDbContext<Tenant, Role, User, GRCDbContext>, IAbpPersistedGrantDbContext
    {
        public virtual DbSet<SalesReminder> SalesReminders { get; set; }

        public virtual DbSet<GRC.Inpection.Inspection> Inspections { get; set; }

        public virtual DbSet<InspectionLocation> InspectionLocations { get; set; }

        public virtual DbSet<InpectionType> InpectionTypes { get; set; }

        public virtual DbSet<ERGateway> ERGatewaies { get; set; }

        public virtual DbSet<AutidTypeTranslate> AutidTypeTranslates { get; set; }

        public virtual DbSet<KPIReportTemplate> KPIReportTemplates { get; set; }

        public virtual DbSet<BCExercise> BCExercises { get; set; }

        public virtual DbSet<DifficultyType> DifficultyTypes { get; set; }

        public virtual DbSet<ExerciseType> ExerciseTypes { get; set; }

        public virtual DbSet<BCPlan> BCPlans { get; set; }

        public virtual DbSet<BCRevoveryStrategy> BCRevoveryStrategies { get; set; }

        public virtual DbSet<SalesVisitService> SalesVisitServices { get; set; }

        public virtual DbSet<SalesWeeklyPlanItem> SalesWeeklyPlanItems { get; set; }

        public virtual DbSet<SalesVisit> SalesVisits { get; set; }

        public virtual DbSet<SalesWeeklyPlan> SalesWeeklyPlans { get; set; }

        public virtual DbSet<SalesTarget> SalesTargets { get; set; }

        public virtual DbSet<SalesCompany> SalesCompanies { get; set; }

        public virtual DbSet<SalesTeamMember> SalesTeamMembers { get; set; }

        public virtual DbSet<SalesTeam> SalesTeams { get; set; }

        public virtual DbSet<SalesService> SalesServices { get; set; }

        public virtual DbSet<SalesCompanyType> SalesCompanyTypes { get; set; }

        public virtual DbSet<SalesArea> SalesAreas { get; set; }

        public virtual DbSet<KPIFormulaDependency> KPIFormulaDependencies { get; set; }

        public virtual DbSet<MOCSubCategory> MOCSubCategories { get; set; }

        public virtual DbSet<MOCCategory> MOCCategories { get; set; }

        public virtual DbSet<ERMAssessment> ERMAssessments { get; set; }

        public virtual DbSet<OrganizationUnitExtended> OrganizationUnitsExtended { get; set; }
        public virtual DbSet<BIVendor> BIVendors { get; set; }

        public virtual DbSet<BIGeneral> BIGenerals { get; set; }

        public virtual DbSet<BIProcess> BIProcesses { get; set; }

        public virtual DbSet<BIDepartment> BIDepartments { get; set; }

        public virtual DbSet<BusinessImpact> BusinessImpacts { get; set; }

        public virtual DbSet<BCMatrix> BCMatrixes { get; set; }

        public virtual DbSet<BCCriticality> BCCriticalities { get; set; }

        public virtual DbSet<BCRecoveryPointObjective> BCRecoveryPointObjectives { get; set; }

        public virtual DbSet<BCResource> BCResources { get; set; }

        public virtual DbSet<BCSoftware> BCSoftwares { get; set; }

        public virtual DbSet<BCDependency> BCDependencies { get; set; }

        public virtual DbSet<BCMSTerm> BCMSTerms { get; set; }

        public virtual DbSet<Vendor> Vendors { get; set; }

        public virtual DbSet<EstimatedLossValue> EstimatedLossValues { get; set; }

        public virtual DbSet<RiskPostMitigation> RiskPostMitigations { get; set; }

        public virtual DbSet<RecentPassword> RecentPasswords { get; set; }

        public virtual DbSet<RiskConsequence> RiskConsequences { get; set; }

        public virtual DbSet<RiskCause> RiskCauses { get; set; }

        public virtual DbSet<Dashboard> Dashboards { get; set; }

        public virtual DbSet<InternalAuditActivityDepartment> InternalAuditActivityDepartments { get; set; }

        public virtual DbSet<TrainingRequired> TrainingRequireds { get; set; }

        public virtual DbSet<SkillSetResult> SkillSetResults { get; set; }

        public virtual DbSet<SkillsetCategory> SkillsetCategories { get; set; }

        public virtual DbSet<TrainingRegister> TrainingRegisters { get; set; }

        public virtual DbSet<SkillSetTraining> SkillSetTrainings { get; set; }

        public virtual DbSet<SkillSetRole> SkillSetRoles { get; set; }

        public virtual DbSet<SkillSet> SkillSets { get; set; }

        public virtual DbSet<Training> Trainings { get; set; }

        public virtual DbSet<Report> Reports { get; set; }

        public virtual DbSet<Location> Locations { get; set; }

        public virtual DbSet<Sector> Sectors { get; set; }

        public virtual DbSet<KPIRisk> KPIRisks { get; set; }

        public virtual DbSet<RecordPermission> RecordPermissions { get; set; }

        public virtual DbSet<ProjectRisk> ProjectRisks { get; set; }

        public virtual DbSet<RiskTypeExample> RiskTypeExamples { get; set; }

        public virtual DbSet<RiskAppetite> RiskAppetites { get; set; }

        public virtual DbSet<KPIDashboardFilter> KPIDashboardFilters { get; set; }

        public virtual DbSet<KPICategory> KPICategories { get; set; }

        public virtual DbSet<RecordGroupType> RecordGroupTypes { get; set; }

        public virtual DbSet<FormFile> FormFiles { get; set; }

        public virtual DbSet<FormEntry> FormEntries { get; set; }

        public virtual DbSet<FormBuilder> FormBuilders { get; set; }

        public virtual DbSet<KPIEntry> KPIEntries { get; set; }

        public virtual DbSet<KPI> KPIs { get; set; }

        public virtual DbSet<RiskIdentification> RiskIdentifications { get; set; }

        public virtual DbSet<RiskCategory> RiskCategories { get; set; }

        public virtual DbSet<TypeOfChange> TypeOfChanges { get; set; }

        public virtual DbSet<ApplicationReminder> ApplicationReminders { get; set; }

        public virtual DbSet<ProjectFileWorkflow> ProjectFileWorkflows { get; set; }

        public virtual DbSet<CalenderEvent> CalenderEvents { get; set; }

        public virtual DbSet<ProjectFile> ProjectFiles { get; set; }

        public virtual DbSet<ProjectTag> ProjectTags { get; set; }

        public virtual DbSet<ProjectDependency> ProjectDependencies { get; set; }

        public virtual DbSet<TaskDependency> TaskDependencies { get; set; }

        public virtual DbSet<TodoAssignee> TodoAssignees { get; set; }

        public virtual DbSet<ProjectAssignee> ProjectAssignees { get; set; }

        public virtual DbSet<Project> Projects { get; set; }

        public virtual DbSet<RiskControl> RiskControls { get; set; }

        public IPrincipalAccessor PrincipalAccessor { get; set; }

        //   protected virtual int? CurrentOUId => GetCurrentUsersOuIdOrNull();
        //protected virtual int? CurrentLocId => GetCurrentUsersLocIdOrNull();
        public string[] OrganizationUnit
        {
            get
            {
                var claim = PrincipalAccessor.Principal?.Claims
                    .FirstOrDefault(c => c.Type == "Application_OrganizationUnits")?.Value;

                return claim != null ? JsonSerializer.Deserialize<string[]>(claim) : new string[0];
            }
        }

        public string[] ParentOrganizationUnit
        {
            get
            {
                var claim = PrincipalAccessor.Principal?.Claims
                    .FirstOrDefault(c => c.Type == "Application_ParentOrganizationUnits")?.Value;

                return claim != null ? JsonSerializer.Deserialize<string[]>(claim) : new string[0];
            }
        }
        public GRCDbContext(DbContextOptions<GRCDbContext> options)
            : base(options)
        {

        }

        //protected virtual int? GetCurrentUsersOuIdOrNull()
        //{
        //    var userOuClaim = PrincipalAccessor.Principal?.Claims.FirstOrDefault(c => c.Type == "Application_OrganizationUnitId");
        //    if (string.IsNullOrEmpty(userOuClaim?.Value))
        //    {
        //        return null;
        //    }

        //    return Convert.ToInt32(userOuClaim.Value);
        //}

        //protected virtual int? GetCurrentUsersLocIdOrNull()
        //{
        //	var userLocClaim = PrincipalAccessor.Principal?.Claims.FirstOrDefault(c => c.Type == "Application_LocationId");
        //	if (string.IsNullOrEmpty(userLocClaim?.Value))
        //	{
        //		return null;
        //	}

        //	return Convert.ToInt32(userLocClaim.Value);
        //}

        protected override bool ShouldFilterEntity<TEntity>(IMutableEntityType entityType)
        {
            if (typeof(IMayHaveOrganizationUnit).IsAssignableFrom(typeof(TEntity)))
            {
                return true;
            }

            return base.ShouldFilterEntity<TEntity>(entityType);
        }

        //protected override Expression<Func<TEntity, bool>> CreateFilterExpression<TEntity>()
        //{
        //    var expression = base.CreateFilterExpression<TEntity>();

        //    if (typeof(IMayHaveOrganizationUnit).IsAssignableFrom(typeof(TEntity)))
        //    {
        //        Expression<Func<TEntity, bool>> mayHaveOUFilter = e => ((IMayHaveOrganizationUnit)e).OrganizationUnitId == CurrentOUId || (((IMayHaveOrganizationUnit)e).OrganizationUnitId == CurrentOUId) == IsOUFilterEnabled;
        //        expression = expression == null ? mayHaveOUFilter : CombineExpressions(expression, mayHaveOUFilter);
        //    }
        //    //if (typeof(IMayHaveLocation).IsAssignableFrom(typeof(TEntity)))
        //    //{
        //    //	Expression<Func<TEntity, bool>> mayHaveLOCFilter = e => ((IMayHaveLocation)e).LocationId == CurrentLocId || (((IMayHaveLocation)e).LocationId == CurrentLocId) == IsLOCFilterEnabled;
        //    //	expression = expression == null ? mayHaveLOCFilter : CombineExpressions(expression, mayHaveLOCFilter);
        //    //}

        //    return expression;
        //}
        protected virtual bool IsOUFilterEnabled => CurrentUnitOfWorkProvider?.Current?.IsFilterEnabled("MayHaveOrganizationUnit") == true;
        //protected virtual bool IsLOCFilterEnabled => CurrentUnitOfWorkProvider?.Current?.IsFilterEnabled("MayHaveLocation") == true;

        public virtual DbSet<IncidentFile> IncidentFiles { get; set; }

        public virtual DbSet<RiskMatrix> RiskMatrixes { get; set; }

        public virtual DbSet<AnalyticsTwelveDetail> AnalyticsTwelveDetails { get; set; }

        public virtual DbSet<AnalyticsTwelve> AnalyticsTwelves { get; set; }

        public virtual DbSet<AnalyticReportDetail> AnalyticReportDetails { get; set; }

        public virtual DbSet<AnalyticReport> AnalyticReports { get; set; }

        public virtual DbSet<AnayticsCategory> AnayticsCategories { get; set; }

        public virtual DbSet<IncidentHarm> IncidentHarms { get; set; }

        public virtual DbSet<LinkedObjective> LinkedObjectives { get; set; }

        public virtual DbSet<TodoPriority> TodoPriorities { get; set; }

        public virtual DbSet<TodoStatus> TodoStatuses { get; set; }

        public virtual DbSet<KeyResult> KeyResults { get; set; }

        public virtual DbSet<Todolist> Todolists { get; set; }
        public virtual DbSet<LinkedCorporateObjective> LinkedCorporateObjectives { get; set; }

        public virtual DbSet<CorporateObjective> CorporateObjectives { get; set; }

        public virtual DbSet<IncidentResponce> IncidentResponces { get; set; }

        public virtual DbSet<IncidentUnsafePractice> IncidentUnsafePractices { get; set; }

        public virtual DbSet<IncidentUnsafeWorkplace> IncidentUnsafeWorkplaces { get; set; }

        public virtual DbSet<IncidentInjuryTreatment> IncidentInjuryTreatments { get; set; }

        public virtual DbSet<IncidentinjuryNature> IncidentinjuryNatures { get; set; }

        public virtual DbSet<IncidentInjusryBodyPart> IncidentInjusryBodyParts { get; set; }

        public virtual DbSet<IncidentInjury> IncidentInjuries { get; set; }

        public virtual DbSet<IncidentVehicleDamage> IncidentVehicleDamages { get; set; }

        public virtual DbSet<IncidentVehicle> IncidentVehicles { get; set; }

        public virtual DbSet<IncidentAssault> IncidentAssaults { get; set; }

        public virtual DbSet<IncidentPrevention> IncidentPreventions { get; set; }

        public virtual DbSet<IncidentUnsafePeople> IncidentUnsafePeoples { get; set; }

        public virtual DbSet<IncidentUnsafeCondition> IncidentUnsafeConditions { get; set; }

        public virtual DbSet<OrganizationalChart> OrganizationalCharts { get; set; }

        public virtual DbSet<IncidentEstimator> IncidentEstimators { get; set; }

        public virtual DbSet<IncidentOtherCost> IncidentOtherCosts { get; set; }

        public virtual DbSet<IncidendSubCost> IncidendSubCosts { get; set; }

        public virtual DbSet<IncidentCost> IncidentCosts { get; set; }

        public virtual DbSet<Country> Countries { get; set; }

        public virtual DbSet<Currency> Currencies { get; set; }

        public virtual DbSet<SuggestedChange> SuggestedChanges { get; set; }

        public virtual DbSet<PossibleCause> PossibleCauses { get; set; }

        public virtual DbSet<EnvironmentCondition> EnvironmentConditions { get; set; }

        public virtual DbSet<IncidentClassification> IncidentClassifications { get; set; }

        public virtual DbSet<InjuryClassification> InjuryClassifications { get; set; }

        public virtual DbSet<BodyPart> BodyParts { get; set; }

        public virtual DbSet<InjuryNature> InjuryNatures { get; set; }

        public virtual DbSet<EventSubCategory> EventSubCategories { get; set; }

        public virtual DbSet<IncidentCostHead> IncidentCostHeads { get; set; }

        public virtual DbSet<IncidentTreatment> IncidentTreatments { get; set; }

        public virtual DbSet<IncidentAnalysis> IncidentAnalysises { get; set; }

        public virtual DbSet<IncidentSubCategory> IncidentSubCategories { get; set; }

        public virtual DbSet<HSESub> HSESubs { get; set; }

        public virtual DbSet<HSEMain> HSEMains { get; set; }

        public virtual DbSet<HSESite> HSESites { get; set; }

        public virtual DbSet<HSECategory> HSECategories { get; set; }

        public virtual DbSet<FiveWhy> FiveWhies { get; set; }

        public virtual DbSet<DocumentActivity> DocumentActivities { get; set; }

        public virtual DbSet<DocumentProcess> DocumentProcesses { get; set; }

        public virtual DbSet<TaskPriority> TaskPriorities { get; set; }

        public virtual DbSet<TaskStatus> TaskStatuses { get; set; }

        public virtual DbSet<AuditFinding> AuditFindings { get; set; }

        public virtual DbSet<ManagementOfChange> ManagementOfChanges { get; set; }

        public virtual DbSet<CorrectiveActionFile> CorrectiveActionFiles { get; set; }

        public virtual DbSet<RCAProposedPerson> RCAProposedPersons { get; set; }

        public virtual DbSet<ProposedActionCommunicate> ProposedActionCommunicates { get; set; }

        public virtual DbSet<RCAProposed> RCAProposeds { get; set; }

        public virtual DbSet<CorrectiveActionCommunicate> CorrectiveActionCommunicates { get; set; }

        public virtual DbSet<CorrectiveAction> CorrectiveActions { get; set; }

        public virtual DbSet<NCSource> NCSources { get; set; }

        public virtual DbSet<Tester> Testers { get; set; }

        public virtual DbSet<RiskHazardResponsibilty> RiskHazardResponsibilties { get; set; }

        public virtual DbSet<HazardResponsibility> HazardResponsibilities { get; set; }

        public virtual DbSet<RiskMitigation> RiskMitigations { get; set; }

        public virtual DbSet<RiskHazard> RiskHazards { get; set; }

        public virtual DbSet<RiskType> RiskTypes { get; set; }

        public virtual DbSet<RiskChangeReason> RiskChangeReasons { get; set; }

        public virtual DbSet<RiskImpact> RiskImpacts { get; set; }

        public virtual DbSet<RiskActivity> RiskActivities { get; set; }

        public virtual DbSet<Risk> Risks { get; set; }

        public virtual DbSet<LegendKey> LegendKeys { get; set; }

        public virtual DbSet<Consequence> Consequences { get; set; }

        public virtual DbSet<Likelihood> Likelihoods { get; set; }

        public virtual DbSet<Weekday> Weekdays { get; set; }

        public virtual DbSet<ProjectBudget> ProjectBudgets { get; set; }

        public virtual DbSet<RequiredResouse> RequiredResouses { get; set; }

        public virtual DbSet<Goal> Goals { get; set; }

        public virtual DbSet<ProjectResource> ProjectResources { get; set; }

        public virtual DbSet<ProjectGoal> ProjectGoals { get; set; }

        public virtual DbSet<ProjectSubType> ProjectSubTypes { get; set; }

        public virtual DbSet<ProjectType> ProjectTypes { get; set; }

        public virtual DbSet<ImprovementProject> ImprovementProjects { get; set; }

        public virtual DbSet<ApplicationComments> ApplicationCommentses { get; set; }

        public virtual DbSet<TblTeamMember> TblTeamMembers { get; set; }

        public virtual DbSet<TblTeam> TblTeams { get; set; }

        public virtual DbSet<Quarter> Quarters { get; set; }

        public virtual DbSet<TaskAssignee> TaskAssignees { get; set; }

        public virtual DbSet<MeetingAttendee> MeetingAttendees { get; set; }

        public virtual DbSet<AuditQuestion> AuditQuestions { get; set; }

        public virtual DbSet<ObjectiveHint> ObjectiveHints { get; set; }

        public virtual DbSet<IncidentCollaboration> IncidentCollaborations { get; set; }

        public virtual DbSet<IncidentComment> IncidentComments { get; set; }

        public virtual DbSet<Incident> Incidents { get; set; }

        public virtual DbSet<IncidentCategory> IncidentCategories { get; set; }

        public virtual DbSet<InterestedPartyIssue> InterestedPartyIssues { get; set; }

        public virtual DbSet<InterestedParty> InterestedParties { get; set; }

        public virtual DbSet<ExternalIssueNegativeImpact> ExternalIssueNegativeImpacts { get; set; }

        public virtual DbSet<ExternalIssuePositiveImpact> ExternalIssuePositiveImpacts { get; set; }

        public virtual DbSet<InternalIssueNegativeImpact> InternalIssueNegativeImpacts { get; set; }

        public virtual DbSet<InternalIssuePositiveImpact> InternalIssuePositiveImpacts { get; set; }

        public virtual DbSet<ContextOfOrganization> ContextOfOrganizations { get; set; }

        public virtual DbSet<ObjectiveResponsibility> ObjectiveResponsibilities { get; set; }

        public virtual DbSet<InternalAuditPlanChecklist> InternalAuditPlanChecklists { get; set; }

        public virtual DbSet<ChecklistDetail> ChecklistDetails { get; set; }

        public virtual DbSet<TblITAssetRegister> TblITAssetRegisters { get; set; }

        public virtual DbSet<TblQMSBreakdownCategory> TblQMSBreakdownCategories { get; set; }

        public virtual DbSet<TblQMSIncomingMaterialCategory> TblQMSIncomingMaterialCategories { get; set; }

        public virtual DbSet<TblQMSChangeType> TblQMSChangeTypes { get; set; }

        public virtual DbSet<TblQMSProductCategory> TblQMSProductCategories { get; set; }

        public virtual DbSet<TblQMSIssueType> TblQMSIssueTypes { get; set; }

        public virtual DbSet<TblQMSIssueCategory> TblQMSIssueCategories { get; set; }

        public virtual DbSet<TblQMSMediaType> TblQMSMediaTypes { get; set; }

        public virtual DbSet<TblQMSDocumentType> TblQMSDocumentTypes { get; set; }

        public virtual DbSet<TblQMSDocumentCategory> TblQMSDocumentCategories { get; set; }

        public virtual DbSet<TblQMSDisposalMethod> TblQMSDisposalMethods { get; set; }

        public virtual DbSet<TblQMSAuditType> TblQMSAuditTypes { get; set; }

        public virtual DbSet<TblQMSAuditCriteria> TblQMSAuditCriterias { get; set; }

        public virtual DbSet<TblHSEHazardSituation> TblHSEHazardSituations { get; set; }

        public virtual DbSet<TblHSEHazardSource> TblHSEHazardSources { get; set; }

        public virtual DbSet<TblHSEHazardCondition> TblHSEHazardConditions { get; set; }

        public virtual DbSet<TblHSEOperationControlType> TblHSEOperationControlTypes { get; set; }

        public virtual DbSet<TblHSEProposedControlType> TblHSEProposedControlTypes { get; set; }

        public virtual DbSet<TblHSEHazardSubCategory> TblHSEHazardSubCategories { get; set; }

        public virtual DbSet<TblHSEHazardCategory> TblHSEHazardCategories { get; set; }

        public virtual DbSet<TblHSEAspectSituation> TblHSEAspectSituations { get; set; }

        public virtual DbSet<TblHSEAspectSource> TblHSEAspectSources { get; set; }

        public virtual DbSet<TblHSEAspectCondition> TblHSEAspectConditions { get; set; }

        public virtual DbSet<TblHSEEnvironmentalImpact> TblHSEEnvironmentalImpacts { get; set; }

        public virtual DbSet<TblHSEEnvironmentalAspect> TblHSEEnvironmentalAspects { get; set; }

        public virtual DbSet<TblHSEHealthRisk> TblHSEHealthRisks { get; set; }

        public virtual DbSet<TblHSESolidWasteType> TblHSESolidWasteTypes { get; set; }

        public virtual DbSet<TblHSESolidWasteUnit> TblHSESolidWasteUnits { get; set; }

        public virtual DbSet<TblHSEWaterWasteUnit> TblHSEWaterWasteUnits { get; set; }

        public virtual DbSet<TblHSEWaterWasteAdditionalControl> TblHSEWaterWasteAdditionalControls { get; set; }

        public virtual DbSet<TblHSEWaterWasteComposition> TblHSEWaterWasteCompositions { get; set; }

        public virtual DbSet<TblHSEAirEmissionUnit> TblHSEAirEmissionUnits { get; set; }

        public virtual DbSet<TblHSEAirEmissionAdditionalControl> TblHSEAirEmissionAdditionalControls { get; set; }

        public virtual DbSet<TblHSEAirEmissionComposition> TblHSEAirEmissionCompositions { get; set; }

        public virtual DbSet<TblHSEWorkPermitStatus> TblHSEWorkPermitStatuses { get; set; }

        public virtual DbSet<TblHSEEmergencyResponseTeam> TblHSEEmergencyResponseTeams { get; set; }

        public virtual DbSet<TblHSEEmergencyContactList> TblHSEEmergencyContactLists { get; set; }

        public virtual DbSet<TblHSEIncidentCategory> TblHSEIncidentCategories { get; set; }

        public virtual DbSet<TblHSEMSDSType> TblHSEMSDSTypes { get; set; }

        public virtual DbSet<TblHSESpecialInstruction> TblHSESpecialInstructions { get; set; }

        public virtual DbSet<TblHSEWorkPermitType> TblHSEWorkPermitTypes { get; set; }

        public virtual DbSet<TblHSEEmployeeCategory> TblHSEEmployeeCategories { get; set; }

        public virtual DbSet<TblHSEEmergencyControlType> TblHSEEmergencyControlTypes { get; set; }

        public virtual DbSet<TblHSEEmergencyType> TblHSEEmergencyTypes { get; set; }

        public virtual DbSet<TblHSEEmergencyImpactMagnitude> TblHSEEmergencyImpactMagnitudes { get; set; }

        public virtual DbSet<TblHSEEmergencyProbableOccurrence> TblHSEEmergencyProbableOccurrences { get; set; }

        public virtual DbSet<TblHSEEmergencyProbableConsequence> TblHSEEmergencyProbableConsequences { get; set; }

        public virtual DbSet<TblHSEEmergencyContactCategory> TblHSEEmergencyContactCategories { get; set; }

        public virtual DbSet<TblFSCompositionUnit> TblFSCompositionUnits { get; set; }

        public virtual DbSet<TblFSCondition> TblFSConditions { get; set; }

        public virtual DbSet<TblFSItem> TblFSItems { get; set; }

        public virtual DbSet<TblPreRequisiteProgram> TblPreRequisitePrograms { get; set; }

        public virtual DbSet<TblPostOperationalCheck> TblPostOperationalChecks { get; set; }

        public virtual DbSet<TblPreOperationalCheck> TblPreOperationalChecks { get; set; }

        public virtual DbSet<TblFSPRPCategory> TblFSPRPCategories { get; set; }

        public virtual DbSet<TblFSUnit> TblFSUnits { get; set; }

        public virtual DbSet<TblITIncidentSubCategory> TblITIncidentSubCategories { get; set; }

        public virtual DbSet<TblITAssetSubCategory> TblITAssetSubCategories { get; set; }

        public virtual DbSet<TblITAssetCategory> TblITAssetCategories { get; set; }

        public virtual DbSet<TblITIncidentCategory> TblITIncidentCategories { get; set; }

        public virtual DbSet<TblAssetSubCategory> TblAssetSubCategories { get; set; }

        public virtual DbSet<TblAssetCategory> TblAssetCategories { get; set; }

        public virtual DbSet<UserDesignation> UserDesignations { get; set; }

        public virtual DbSet<InternalIssueImpact> InternalIssueImpacts { get; set; }

        public virtual DbSet<InternalIssue> InternalIssues { get; set; }

        public virtual DbSet<ExternalIssueImpact> ExternalIssueImpacts { get; set; }

        public virtual DbSet<ExternalIssue> ExternalIssues { get; set; }

        public virtual DbSet<ContextImpact> ContextImpacts { get; set; }

        public virtual DbSet<ContextIssue> ContextIssues { get; set; }

        public virtual DbSet<IssueCategory> IssueCategories { get; set; }

        public virtual DbSet<IssueType> IssueTypes { get; set; }

        public virtual DbSet<Equipment> Equipments { get; set; }

        public virtual DbSet<AssetType> AssetTypes { get; set; }

        public virtual DbSet<Calibration> Calibrations { get; set; }

        public virtual DbSet<FollowUp> FollowUps { get; set; }

        public virtual DbSet<ActionPlanResposibility> ActionPlanResposibilities { get; set; }

        public virtual DbSet<ActionPlan> ActionPlans { get; set; }

        public virtual DbSet<Objective> Objectives { get; set; }

        public virtual DbSet<LTMonitoringFrequency> LTMonitoringFrequencies { get; set; }

        public virtual DbSet<LTProcess> LTProcesses { get; set; }

        public virtual DbSet<ObjectiveLevel> ObjectiveLevels { get; set; }

        public virtual DbSet<DocumentChangeRight> DocumentChangeRights { get; set; }

        public virtual DbSet<DocumentViewRight> DocumentViewRights { get; set; }

        public virtual DbSet<DocumentFlowLine> DocumentFlowLines { get; set; }

        public virtual DbSet<DocumentManagementReviewer> DocumentManagementReviewers { get; set; }

        public virtual DbSet<AgendaTask> AgendaTasks { get; set; }

        public virtual DbSet<AgendaMinute> AgendaMinutes { get; set; }

        public virtual DbSet<ManagementReviewParticipant> ManagementReviewParticipants { get; set; }

        public virtual DbSet<ManagementReviewAgenda> ManagementReviewAgendas { get; set; }

        public virtual DbSet<ManagementReview> ManagementReviews { get; set; }

        public virtual DbSet<ChecklistSubClause> ChecklistSubClauses { get; set; }

        public virtual DbSet<ManagementSystemType> ManagementSystemTypes { get; set; }

        public virtual DbSet<OrganizationProcess> OrganizationProcesses { get; set; }

        public virtual DbSet<ChecklistQuestionOrganizationProcess> ChecklistQuestionOrganizationProcesses { get; set; }

        public virtual DbSet<ChecklistQuestion> ChecklistQuestions { get; set; }

        public virtual DbSet<ChecklistMaster> ChecklistMasters { get; set; }

        public virtual DbSet<DocumentManagement> DocumentManagements { get; set; }

        public virtual DbSet<DisposalMethod> DisposalMethods { get; set; }

        public virtual DbSet<MediaType> MediaTypes { get; set; }

        public virtual DbSet<DocumentCategory> DocumentCategories { get; set; }

        public virtual DbSet<DocumentType> DocumentTypes { get; set; }

        public virtual DbSet<InternalAuditActivityAuditTeam> InternalAuditActivityAuditTeams { get; set; }

        public virtual DbSet<InternalAuditActivityAuditor> InternalAuditActivityAuditors { get; set; }

        public virtual DbSet<InternalAuditActivity> InternalAuditActivities { get; set; }

        public virtual DbSet<InternalAuditPlanAuditTeam> InternalAuditPlanAuditTeams { get; set; }

        public virtual DbSet<InternalAuditPlanAuditor> InternalAuditPlanAuditors { get; set; }

        public virtual DbSet<InternalAuditPlan> InternalAuditPlans { get; set; }

        public virtual DbSet<InternalAuditScheduleAuditCriterias> InternalAuditScheduleAuditCriteriases { get; set; }

        public virtual DbSet<InternalAuditScheduleDepartments> InternalAuditScheduleDepartmentses { get; set; }

        public virtual DbSet<MeetingAgendas> MeetingAgendas { get; set; }

        public virtual DbSet<InternalAuditSchedule> InternalAuditSchedules { get; set; }

        public virtual DbSet<LTMeetingType> LTMeetingTypes { get; set; }

        public virtual DbSet<LTAuditCriteria> LTAuditCriterias { get; set; }

        public virtual DbSet<LTAuditType> LTAuditTypes { get; set; }

        public virtual DbSet<LTDesignation> LTDesignations { get; set; }

        /* Define an IDbSet for each entity of the application */

        //Master Entities

        //public DbSet<AssetType> AssetTypes { get; set; }
        //public DbSet<AuditType> AuditTypes { get; set; }
        //public DbSet<AuditCriteria> AuditCriterias { get; set; }
        //public DbSet<ManagementSystemType> ManagementSystemTypes { get; set; }
        //public DbSet<ProductStage> ProductStages { get; set; }
        //public DbSet<ResourceType> ResourceTypes { get; set; }
        //public DbSet<Site> Sites { get; set; }

        // Audit Entities
        //public DbSet<InternalAuditPlan> InternalAuditPlans { get; set; }
        //public DbSet<InternalAuditSchedule> InternalAuditSchedules { get; set; }
        //public DbSet<MasterInternalAuditChecklist> MasterInternalAuditChecklists { get; set; }
        //public DbSet<MasterInternalAuditChecklistQuestion> MasterInternalAuditChecklistQuestions { get; set; }

        //// Non Conformance Entities

        //public DbSet<NC> NCs { get; set; }
        //public DbSet<NCCost> NCCosts { get; set; }

        //// Context Of Organization Entities

        //public DbSet<COO> COOs { get; set; }
        //public DbSet<ExternalContext> ExternalContexts { get; set; }
        //public DbSet<InternalContext> InternalContexts { get; set; }
        //public DbSet<InterestedParty> InterestedParties { get; set; }
        //public DbSet<Scope> Scopes { get; set; }
        //public DbSet<LifeCycleManagement> LifeCycleManagements { get; set; }

        //// Risk And Opportunity Entities

        //public DbSet<RiskOpportunity> RiskOpportunities { get; set; }

        //// HR Entities

        //public DbSet<Designation> Designations { get; set; }
        //public DbSet<Training> Trainings { get; set; }
        //public DbSet<Trainee> Trainees { get; set; }
        //public DbSet<IdealCompetence> IdealCompetences { get; set; }
        //public DbSet<IdealCompetencelist> IdealCompetencelists { get; set; }

        //// Marketing Entities

        //public DbSet<Enquiry> Enquiries { get; set; }
        //public DbSet<EnquiryFollowUp> EnquiryFollowUps { get; set; }
        //public DbSet<EnquiryInternalProposal> EnquiryInternalProposals { get; set; }
        //public DbSet<CustomerFeedback> CustomerFeedbacks { get; set; }

        //// DAD Entities

        //public DbSet<DAD> DADs { get; set; }
        //public DbSet<DADPlanning> DADPlannings { get; set; }
        //public DbSet<DADinput> DADinputs { get; set; }
        //public DbSet<DADOutput> DADOutputs { get; set; }
        //public DbSet<DADReview> DADReviews { get; set; }
        //public DbSet<DADVerification> DADVerifications { get; set; }
        //public DbSet<DADValidation> DADValidation { get; set; }
        //public DbSet<DADChange> DADChanges { get; set; }

        //// Operations Entities

        //public DbSet<ProcessIdentification> ProcessIdentifications { get; set; }
        //public DbSet<Procedure> Procedures { get; set; }
        //public DbSet<Input> Inputs { get; set; }
        //public DbSet<Output> Outputs { get; set; }
        //public DbSet<ProcessEffectiveness> ProcessEffectivenesses { get; set; }
        //public DbSet<RawMaterial> RawMaterials { get; set; }
        //public DbSet<Product> Products { get; set; }
        //public DbSet<WorkOrder> WorkOrders { get; set; }
        //public DbSet<OperationPlanning> OperationPlannings { get; set; }
        //public DbSet<ProcessValidation> ProcessValidations { get; set; }
        //public DbSet<ProcessControl> ProcessControls { get; set; }
        //public DbSet<ExecutionPlan> ExecutionPlans { get; set; }
        //public DbSet<ExecutionPlanProcess> ExecutionPlanProcesses { get; set; }
        //public DbSet<Equipment> Equipments { get; set; }
        //public DbSet<CalibrationSchedule> CalibrationSchedules { get; set; }
        //public DbSet<CalibrationScheduleItem> CalibrationScheduleItems { get; set; }
        //public DbSet<PreventiveMaintenanceSchedule> PreventiveMaintenanceSchedules { get; set; }
        //public DbSet<PreventiveMaintenanceScheduleItem> PreventiveMaintenanceScheduleItems { get; set; }
        //public DbSet<BreakdownRecord> BreakdownRecords { get; set; }
        //public DbSet<ExternalProperty> ExternalProperties { get; set; }
        //public DbSet<KPI> KPIs { get; set; }
        //public DbSet<ChangeManagement> ChangeManagements { get; set; }

        //// PolicyAndObjective Entities

        //public DbSet<Policy> Policies { get; set; }
        //public DbSet<Objective> Objectives { get; set; }

        //// PolicyAndObjective Entities

        //public DbSet<ManagementReviewMeeting> ManagementReviewMeetings { get; set; }
        //public DbSet<ManagementReviewMeetingAgenda> ManagementReviewMeetingAgendas { get; set; }

        //// Purchase Entities

        //public DbSet<Supplier> Suppliers { get; set; }
        //public DbSet<SupplierReevaluation> SupplierReevaluations { get; set; }
        //public DbSet<SupplierReevaluationParameter> SupplierReevaluationParameters { get; set; }
        //public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
        //public DbSet<PurchaseOrderItem> PurchaseOrderItems { get; set; }

        //// Quality Entities

        //public DbSet<IncomingInspectionQP> IncomingInspectionQPs { get; set; }
        //public DbSet<IncomingInspectionQPParameter> IncomingInspectionQPParameters { get; set; }
        //public DbSet<InProcessQP> InProcessQPs { get; set; }
        //public DbSet<InProcessQPParameter> InProcessQPParameters { get; set; }
        //public DbSet<FinalInspectionQP> FinalInspectionQPs { get; set; }
        //public DbSet<FinalInspectionQPParameter> FinalInspectionQPParameters { get; set; }

        //// DocumentedInformation Entities
        // public DbSet<Documentation> Documentations { get; set; }

        //Core System Entities

        // Task Entities

        public virtual DbSet<BinaryObject> BinaryObjects { get; set; }

        public virtual DbSet<Friendship> Friendships { get; set; }

        public virtual DbSet<ChatMessage> ChatMessages { get; set; }

        public virtual DbSet<SubscribableEdition> SubscribableEditions { get; set; }

        public virtual DbSet<SubscriptionPayment> SubscriptionPayments { get; set; }

        public virtual DbSet<Invoice> Invoices { get; set; }

        public virtual DbSet<PersistedGrantEntity> PersistedGrants { get; set; }

        public virtual DbSet<SubscriptionPaymentExtensionData> SubscriptionPaymentExtensionDatas { get; set; }

        public virtual DbSet<UserDelegation> UserDelegations { get; set; }

        // Sales Visit Manager entities

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SalesReminder>(s =>
            {
                s.HasIndex(e => new { e.TenantId });
            });
            modelBuilder.Entity<GRC.Inpection.Inspection>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<InspectionLocation>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<InpectionType>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ERGateway>(x =>
                       {
                           x.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<KPIReportTemplate>(k =>
                       {
                           k.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<BCExercise>(b =>
                       {
                           b.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<DifficultyType>(d =>
                       {
                           d.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ExerciseType>(x =>
                       {
                           x.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<BCPlan>(b =>
                       {
                           b.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<BCRevoveryStrategy>(b =>
                       {
                           b.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<SalesVisitService>(s =>
                       {
                           s.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<SalesWeeklyPlanItem>(s =>
                       {
                           s.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<SalesVisit>(s =>
                       {
                           s.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<SalesWeeklyPlan>(s =>
                       {
                           s.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<SalesTarget>(s =>
                       {
                           s.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<SalesCompany>(s =>
                       {
                           s.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<SalesTeamMember>(s =>
                       {
                           s.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<SalesTeam>(s =>
                       {
                           s.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<SalesService>(s =>
                       {
                           s.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<SalesCompanyType>(s =>
                       {
                           s.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<SalesArea>(s =>
                       {
                           s.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<KPIFormulaDependency>(k =>
                       {
                           k.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<MOCSubCategory>(m =>
                       {
                           m.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<MOCCategory>(m =>
                       {
                           m.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ERMAssessment>(x =>
                       {
                           x.HasIndex(e => new { e.TenantId });
                       });

            modelBuilder.Entity<BCDependency>(b =>
            {
                b.HasIndex(e => new { e.TenantId });
            });
            modelBuilder.Entity<BIVendor>(b =>
                       {
                           b.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<BIGeneral>(b =>
                       {
                           b.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<BIDepartment>(b =>
                       {
                           b.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<BCDependency>(b =>
                       {
                           b.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<BIProcess>(b =>
                       {
                           b.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<BusinessImpact>(b =>
                       {
                           b.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<BIProcess>(b =>
                       {
                           b.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<BIDepartment>(b =>
                       {
                           b.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<BusinessImpact>(b =>
                       {
                           b.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<BCMatrix>(b =>
                       {
                           b.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<BCCriticality>(b =>
                       {
                           b.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<BCRecoveryPointObjective>(b =>
                       {
                           b.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<BCResource>(b =>
                       {
                           b.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<BCSoftware>(b =>
                       {
                           b.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<BCDependency>(b =>
                       {
                           b.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<BCMSTerm>(b =>
                       {
                           b.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<Vendor>(v =>
                       {
                           v.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<EstimatedLossValue>(x =>
                                  {
                                      x.HasIndex(e => new { e.TenantId });
                                  });
            modelBuilder.Entity<RiskPostMitigation>(r =>
                       {
                           r.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<RecentPassword>(r =>
            {
                r.HasIndex(e => new { e.TenantId });
            });
            modelBuilder.Entity<RiskConsequence>(r =>
                       {
                           r.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<RiskCause>(r =>
                       {
                           r.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<Dashboard>(d =>
                       {
                           d.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TrainingRequired>(t =>
                                  {
                                      t.HasIndex(e => new { e.TenantId });
                                  });
            modelBuilder.Entity<SkillSetResult>(s =>
                       {
                           s.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TrainingRegister>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<SkillsetCategory>(s =>
                       {
                           s.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<SkillSetTraining>(s =>
                       {
                           s.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<SkillSetRole>(s =>
                       {
                           s.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<SkillSet>(s =>
                       {
                           s.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TrainingRegister>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<SkillSetTraining>(s =>
                       {
                           s.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<SkillSetRole>(s =>
                       {
                           s.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<SkillSet>(s =>
                       {
                           s.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<Training>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<Report>(r =>
                       {
                           r.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<Location>(l =>
                       {
                           l.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<KPIRisk>(k =>
                       {
                           k.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<RecordPermission>(r =>
                       {
                           r.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ProjectRisk>(p =>
                       {
                           p.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ProjectRisk>(r =>
                       {
                           r.HasIndex(e => new { e.TenantId });
                       });

            modelBuilder.Entity<RiskTypeExample>(r =>
            {
                r.HasIndex(e => new { e.TenantId });
            });
            modelBuilder.Entity<RiskAppetite>(r =>
            {
                r.HasIndex(e => new { e.TenantId });
            });
            modelBuilder.Entity<KPIDashboardFilter>(k =>
                       {
                           k.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<KPICategory>(k =>
                       {
                           k.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<KPIEntry>(k =>
                       {
                           k.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<RecordGroupType>(r =>
                       {
                           r.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<FormFile>(f =>
                       {
                           f.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<FormEntry>(f =>
                       {
                           f.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<FormBuilder>(f =>
                       {
                           f.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<KPIEntry>(k =>
                       {
                           k.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<KPI>(k =>
                       {
                           k.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ManagementOfChange>(m =>
                       {
                           m.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<RiskIdentification>(r =>
                       {
                           r.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ManagementOfChange>(m =>
                       {
                           m.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<RiskIdentification>(r =>
                       {
                           r.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<RiskCategory>(r =>
                       {
                           r.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TypeOfChange>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ApplicationReminder>(a =>
                       {
                           a.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ProjectFileWorkflow>(p =>
                       {
                           p.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<CalenderEvent>(c =>
                       {
                           c.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ProjectFile>(p =>
                       {
                           p.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ProjectTag>(p =>
                       {
                           p.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ProjectDependency>(p =>
                       {
                           p.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TaskDependency>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TodoAssignee>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ProjectAssignee>(p =>
                       {
                           p.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<Project>(p =>
                       {
                           p.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<RiskControl>(r =>
                       {
                           r.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentFile>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<RiskMatrix>(r =>
                       {
                           r.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<AnalyticsTwelveDetail>(a =>
                       {
                           a.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<AnalyticsTwelve>(a =>
                       {
                           a.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<AnalyticReportDetail>(a =>
                       {
                           a.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<AnalyticReport>(a =>
                       {
                           a.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<AnayticsCategory>(a =>
                       {
                           a.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentHarm>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<LinkedObjective>(l =>
                       {
                           l.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TodoPriority>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TodoStatus>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<LinkedCorporateObjective>(l =>
                       {
                           l.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<CorporateObjective>(c =>
                       {
                           c.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentResponce>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentUnsafePractice>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentUnsafeWorkplace>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentInjuryTreatment>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentinjuryNature>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentInjusryBodyPart>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentInjury>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentVehicleDamage>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentVehicle>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentAssault>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentPrevention>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentUnsafePeople>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentUnsafeCondition>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<OrganizationalChart>(o =>
                       {
                           o.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentEstimator>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentOtherCost>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidendSubCost>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentCost>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<Country>(c =>
                       {
                           c.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<Currency>(c =>
                       {
                           c.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<SuggestedChange>(s =>
                       {
                           s.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<PossibleCause>(p =>
                       {
                           p.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<EnvironmentCondition>(x =>
                       {
                           x.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentClassification>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<InjuryClassification>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<BodyPart>(b =>
                       {
                           b.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<InjuryNature>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<EventSubCategory>(x =>
                       {
                           x.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentCostHead>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentTreatment>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentAnalysis>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentSubCategory>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<HSESub>(h =>
                       {
                           h.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<HSEMain>(h =>
                       {
                           h.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<HSESite>(h =>
                       {
                           h.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<HSECategory>(h =>
                       {
                           h.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<FiveWhy>(f =>
                       {
                           f.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<DocumentActivity>(d =>
                       {
                           d.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<DocumentProcess>(d =>
                       {
                           d.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TaskPriority>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TaskStatus>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<AuditFinding>(a =>
                       {
                           a.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ManagementOfChange>(m =>
                       {
                           m.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<CorrectiveActionFile>(c =>
                       {
                           c.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<RCAProposedPerson>(r =>
                       {
                           r.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ProposedActionCommunicate>(p =>
                       {
                           p.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<RCAProposed>(r =>
                       {
                           r.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<CorrectiveActionCommunicate>(c =>
                       {
                           c.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<CorrectiveAction>(c =>
                       {
                           c.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<NCSource>(n =>
                       {
                           n.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<Tester>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<RiskHazardResponsibilty>(r =>
                       {
                           r.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<HazardResponsibility>(h =>
                       {
                           h.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<RiskMitigation>(r =>
                       {
                           r.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<RiskHazard>(r =>
                       {
                           r.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<RiskType>(r =>
                       {
                           r.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<RiskChangeReason>(r =>
            {
                r.HasIndex(e => new { e.TenantId });
            });
            modelBuilder.Entity<RiskImpact>(r =>
            {
                r.HasIndex(e => new { e.TenantId });
            });
            modelBuilder.Entity<RiskActivity>(r =>
                       {
                           r.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<Risk>(r =>
                       {
                           r.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<LegendKey>(l =>
                       {
                           l.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<Consequence>(c =>
                       {
                           c.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<Likelihood>(l =>
                       {
                           l.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<Weekday>(w =>
                       {
                           w.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ProjectBudget>(p =>
                       {
                           p.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<RequiredResouse>(r =>
                       {
                           r.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<Goal>(g =>
                       {
                           g.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ProjectResource>(p =>
                       {
                           p.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ProjectGoal>(p =>
                       {
                           p.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ProjectSubType>(p =>
                       {
                           p.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ProjectType>(p =>
                       {
                           p.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ImprovementProject>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ApplicationComments>(a =>
                       {
                           a.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblTeamMember>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblTeam>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<KeyResult>(k =>
                       {
                           k.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<Quarter>(q =>
                       {
                           q.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TaskAssignee>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<Todolist>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<MeetingAttendee>(m =>
                       {
                           m.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<AuditQuestion>(a =>
                       {
                           a.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ObjectiveHint>(o =>
                       {
                           o.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentCollaboration>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentComment>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<Incident>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IncidentCategory>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<InterestedPartyIssue>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<InterestedParty>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ExternalIssueNegativeImpact>(x =>
                       {
                           x.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ExternalIssuePositiveImpact>(x =>
                       {
                           x.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<InternalIssueNegativeImpact>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<InternalIssuePositiveImpact>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ContextOfOrganization>(c =>
                       {
                           c.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ObjectiveResponsibility>(o =>
                       {
                           o.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<InternalAuditPlanChecklist>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ChecklistDetail>(c =>
                       {
                           c.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblITAssetRegister>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblQMSBreakdownCategory>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblQMSIncomingMaterialCategory>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblQMSChangeType>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblQMSProductCategory>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblQMSIssueType>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblQMSIssueCategory>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblQMSMediaType>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblQMSDocumentType>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblQMSDocumentCategory>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblQMSDisposalMethod>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblQMSAuditType>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblQMSAuditCriteria>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEHazardSituation>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEHazardSource>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEHazardCondition>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEOperationControlType>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEProposedControlType>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEHazardSubCategory>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEHazardCategory>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEAspectSituation>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEAspectSource>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEAspectCondition>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEEnvironmentalImpact>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEEnvironmentalAspect>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEHealthRisk>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSESolidWasteType>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSESolidWasteUnit>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEWaterWasteUnit>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEWaterWasteAdditionalControl>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEWaterWasteComposition>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEAirEmissionUnit>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEAirEmissionAdditionalControl>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEAirEmissionComposition>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEWorkPermitStatus>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEEmergencyResponseTeam>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEEmergencyContactList>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEIncidentCategory>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEMSDSType>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSESpecialInstruction>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEWorkPermitType>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEEmployeeCategory>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEEmergencyControlType>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEEmergencyType>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEEmergencyImpactMagnitude>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEEmergencyProbableOccurrence>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEEmergencyProbableConsequence>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblHSEEmergencyContactCategory>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblFSCompositionUnit>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblFSCondition>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblFSItem>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblPreRequisiteProgram>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblPostOperationalCheck>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblPreOperationalCheck>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblFSPRPCategory>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblFSUnit>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblITIncidentSubCategory>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblITAssetSubCategory>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblITAssetCategory>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblITIncidentCategory>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblAssetSubCategory>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<TblAssetCategory>(t =>
                       {
                           t.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<UserDesignation>(u =>
                       {
                           u.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<InternalIssueImpact>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<InternalIssue>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ExternalIssueImpact>(x =>
                       {
                           x.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ExternalIssue>(x =>
                       {
                           x.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ContextImpact>(c =>
                       {
                           c.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ContextIssue>(c =>
                       {
                           c.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IssueCategory>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<IssueType>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<Equipment>(x =>
                       {
                           x.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<AssetType>(a =>
                       {
                           a.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<Calibration>(c =>
                       {
                           c.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<FollowUp>(f =>
                       {
                           f.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ActionPlanResposibility>(a =>
                       {
                           a.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ActionPlan>(a =>
                       {
                           a.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<Objective>(o =>
                       {
                           o.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<LTMonitoringFrequency>(l =>
                       {
                           l.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<LTProcess>(l =>
                       {
                           l.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ObjectiveLevel>(o =>
                       {
                           o.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<DocumentChangeRight>(d =>
                       {
                           d.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<DocumentViewRight>(d =>
                       {
                           d.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<DocumentFlowLine>(d =>
                       {
                           d.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<DocumentManagementReviewer>(d =>
                       {
                           d.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<AgendaTask>(a =>
                       {
                           a.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<AgendaMinute>(a =>
                       {
                           a.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ManagementReviewParticipant>(m =>
                       {
                           m.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ManagementReviewAgenda>(m =>
                       {
                           m.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ManagementReview>(m =>
                       {
                           m.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ChecklistSubClause>(c =>
                       {
                           c.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ManagementSystemType>(m =>
                       {
                           m.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<OrganizationProcess>(o =>
                       {
                           o.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ChecklistQuestionOrganizationProcess>(c =>
                       {
                           c.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ChecklistQuestion>(c =>
                       {
                           c.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<ChecklistMaster>(c =>
                       {
                           c.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<InternalAuditActivity>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<DocumentManagement>(d =>
                       {
                           d.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<DisposalMethod>(d =>
                       {
                           d.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<MediaType>(m =>
                       {
                           m.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<DocumentCategory>(d =>
                       {
                           d.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<DocumentType>(d =>
                       {
                           d.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<MeetingAgendas>(m =>
                       {
                           m.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<InternalAuditSchedule>(i =>
                       {
                           i.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<LTMeetingType>(l =>
                       {
                           l.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<LTAuditCriteria>(l =>
                       {
                           l.HasIndex(e => new { e.TenantId });
                       });

            modelBuilder.Entity<LTDesignation>(l =>
                       {
                           l.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<BinaryObject>(b =>
                       {
                           b.HasIndex(e => new { e.TenantId });
                       });

            modelBuilder.Entity<ChatMessage>(b =>
            {
                b.HasIndex(e => new { e.TenantId, e.UserId, e.ReadState });
                b.HasIndex(e => new { e.TenantId, e.TargetUserId, e.ReadState });
                b.HasIndex(e => new { e.TargetTenantId, e.TargetUserId, e.ReadState });
                b.HasIndex(e => new { e.TargetTenantId, e.UserId, e.ReadState });
            });

            modelBuilder.Entity<Friendship>(b =>
            {
                b.HasIndex(e => new { e.TenantId, e.UserId });
                b.HasIndex(e => new { e.TenantId, e.FriendUserId });
                b.HasIndex(e => new { e.FriendTenantId, e.UserId });
                b.HasIndex(e => new { e.FriendTenantId, e.FriendUserId });
            });

            modelBuilder.Entity<Tenant>(b =>
            {
                b.HasIndex(e => new { e.SubscriptionEndDateUtc });
                b.HasIndex(e => new { e.CreationTime });
            });

            modelBuilder.Entity<SubscriptionPayment>(b =>
            {
                b.HasIndex(e => new { e.Status, e.CreationTime });
                b.HasIndex(e => new { PaymentId = e.ExternalPaymentId, e.Gateway });
            });

            modelBuilder.Entity<SubscriptionPaymentExtensionData>(b =>
            {
                b.HasQueryFilter(m => !m.IsDeleted)
                    .HasIndex(e => new { e.SubscriptionPaymentId, e.Key, e.IsDeleted })
                    .IsUnique();
            });

            modelBuilder.Entity<UserDelegation>(b =>
            {
                b.HasIndex(e => new { e.TenantId, e.SourceUserId });
                b.HasIndex(e => new { e.TenantId, e.TargetUserId });
            });

            modelBuilder.ConfigurePersistedGrantEntity();
        }
    }
}