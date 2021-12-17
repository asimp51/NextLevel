using GRC.Inpection.Dtos;
using GRC.Inpection;
using GRC.HSE.Dtos;
using GRC.HSE;
using GRC.MOC.Dtos;
using GRC.MOC;
using GRC.CAR.Dtos;
using GRC.CAR;
using GRC.Test.Dtos;
using GRC.Test;
using GRC.RiskManagement.Dtos;
using GRC.RiskManagement;

using GRC.Improvement.Dtos;
using GRC.Improvement;
using GRC.Common.Dtos;
using GRC.Common;
using GRC.Lookups.Dtos;
using GRC.Lookups;
using GRC.QMS.InternalAudit.Question.Dtos;
using GRC.QMS.InternalAudit.Question;
using GRC.Inspection.Dtos;
using GRC.Inspection;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.QMS.App.InternalAudit;
using GRC.ISMS.App.Asset.Dtos;
using GRC.ISMS.App.Asset;
using GRC.QMS.Master.Operations.Dtos;
using GRC.QMS.Master.Operations;
using GRC.QMS.Master.OrganizationContext.Dtos;
using GRC.QMS.Master.OrganizationContext;
using GRC.QMS.Master.DocumentControl.Dtos;
using GRC.QMS.Master.DocumentControl;
using GRC.QMS.Master.Audit.Dtos;
using GRC.QMS.Master.Audit;
using GRC.HSE.Master.Planning.Dtos;
using GRC.HSE.Master.Planning;
using GRC.HSE.Master.WasteManagement.Dtos;
using GRC.HSE.Master.WasteManagement;
using GRC.HSE.Master.Operations.Dtos;
using GRC.HSE.Master.Operations;
using GRC.HSE.Operations;
using GRC.FSMS.Master.Planning.Dtos;
using GRC.FSMS.Master.Planning;
using GRC.FSMS.Master.PRP.Monitoring.Cleaning.Dtos;
using GRC.FSMS.Master.PRP.Monitoring.Cleaning;
using GRC.FSMS.Master.PRP.Monitoring.Dtos;
using GRC.FSMS.Master.PRP.Monitoring;
using GRC.FSMS.Master.PRP.Dtos;
using GRC.FSMS.Master.PRP;
using GRC.FSMS.Master.Recal.Dtos;
using GRC.FSMS.Master.Recal;
using GRC.ISMS.Master.Dtos;
using GRC.ISMS.Master;
using GRC.ISMS.Dtos;
using GRC.ISMS;
using GRC.OrganizationContext.Dtos;
using GRC.OrganizationContext;
using GRC.CalibrationManagement.Dtos;
using GRC.CalibrationManagement;
using GRC.ObjectiveManagement.Dtos;
using GRC.ObjectiveManagement;
using GRC.DocumentControl.Dtos;
using GRC.DocumentControl;
using GRC.InternalAudit.Dtos;
using GRC.InternalAudit;
using GRC.MRM.Dtos;
using GRC.MRM;
using GRC.LookUps.Dtos;
using GRC.LookUps;
using Abp.Application.Editions;
using Abp.Application.Features;
using Abp.Auditing;
using Abp.Authorization;
using Abp.Authorization.Users;
using Abp.DynamicEntityParameters;
using Abp.EntityHistory;
using Abp.Localization;
using Abp.Notifications;
using Abp.Organizations;
using Abp.UI.Inputs;
using Abp.Webhooks;
using AutoMapper;
using GRC.Auditing.Dto;
using GRC.Authorization.Accounts.Dto;
using GRC.Authorization.Delegation;
using GRC.Authorization.Permissions.Dto;
using GRC.Authorization.Roles;
using GRC.Authorization.Roles.Dto;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Delegation.Dto;
using GRC.Authorization.Users.Dto;
using GRC.Authorization.Users.Importing.Dto;
using GRC.Authorization.Users.Profile.Dto;
using GRC.Chat;
using GRC.Chat.Dto;
using GRC.DynamicEntityParameters.Dto;
using GRC.Editions;
using GRC.Editions.Dto;
using GRC.Friendships;
using GRC.Friendships.Cache;
using GRC.Friendships.Dto;
using GRC.Localization.Dto;
using GRC.MultiTenancy;
using GRC.MultiTenancy.Dto;
using GRC.MultiTenancy.HostDashboard.Dto;
using GRC.MultiTenancy.Payments;
using GRC.MultiTenancy.Payments.Dto;
using GRC.Notifications.Dto;
using GRC.Organizations.Dto;
using GRC.Sessions.Dto;
using GRC.WebHooks.Dto;

namespace GRC
{
    internal static class CustomDtoMapper
    {
        public static void CreateMappings(IMapperConfigurationExpression configuration)
        {
            configuration.CreateMap<CreateOrEditIncidentTreatmentDto, IncidentTreatment>().ReverseMap();
            configuration.CreateMap<IncidentTreatmentDto, IncidentTreatment>().ReverseMap();
            configuration.CreateMap<CreateOrEditIncidentAnalysisDto, IncidentAnalysis>().ReverseMap();
            configuration.CreateMap<IncidentAnalysisDto, IncidentAnalysis>().ReverseMap();
            configuration.CreateMap<CreateOrEditIncidentSubCategoryDto, IncidentSubCategory>().ReverseMap();
            configuration.CreateMap<IncidentSubCategoryDto, IncidentSubCategory>().ReverseMap();
            configuration.CreateMap<CreateOrEditHSESubDto, HSESub>().ReverseMap();
            configuration.CreateMap<HSESubDto, HSESub>().ReverseMap();
            configuration.CreateMap<CreateOrEditHSEMainDto, HSEMain>().ReverseMap();
            configuration.CreateMap<HSEMainDto, HSEMain>().ReverseMap();
            configuration.CreateMap<CreateOrEditHSESiteDto, HSESite>().ReverseMap();
            configuration.CreateMap<HSESiteDto, HSESite>().ReverseMap();
            configuration.CreateMap<CreateOrEditHSECategoryDto, HSECategory>().ReverseMap();
            configuration.CreateMap<HSECategoryDto, HSECategory>().ReverseMap();
            configuration.CreateMap<CreateOrEditFiveWhyDto, FiveWhy>().ReverseMap();
            configuration.CreateMap<FiveWhyDto, FiveWhy>().ReverseMap();
            configuration.CreateMap<FiveWhyDto, dynamic>().ReverseMap();


            configuration.CreateMap<CreateOrEditDocumentActivityDto, DocumentActivity>().ReverseMap();
            configuration.CreateMap<DocumentActivityDto, DocumentActivity>().ReverseMap();
            configuration.CreateMap<CreateOrEditDocumentProcessDto, DocumentProcess>().ReverseMap();
            configuration.CreateMap<DocumentProcessDto, DocumentProcess>().ReverseMap();
            configuration.CreateMap<CreateOrEditTaskPriorityDto, TaskPriority>().ReverseMap();
            configuration.CreateMap<TaskPriorityDto, TaskPriority>().ReverseMap();
            configuration.CreateMap<CreateOrEditTaskStatusDto, TaskStatus>().ReverseMap();
            configuration.CreateMap<TaskStatusDto, TaskStatus>().ReverseMap();
            configuration.CreateMap<CreateOrEditAuditFindingDto, AuditFinding>().ReverseMap();
            configuration.CreateMap<AuditFindingDto, AuditFinding>().ReverseMap();
            configuration.CreateMap<CreateOrEditManagementOfChangeDto, ManagementOfChange>().ReverseMap();
            configuration.CreateMap<ManagementOfChangeDto, ManagementOfChange>().ReverseMap();
            configuration.CreateMap<CreateOrEditCorrectiveActionFileDto, CorrectiveActionFile>().ReverseMap();
            configuration.CreateMap<CorrectiveActionFileDto, CorrectiveActionFile>().ReverseMap();
            configuration.CreateMap<CreateOrEditRCAProposedPersonDto, RCAProposedPerson>().ReverseMap();
            configuration.CreateMap<RCAProposedPersonDto, RCAProposedPerson>().ReverseMap();
            configuration.CreateMap<CreateOrEditProposedActionCommunicateDto, ProposedActionCommunicate>().ReverseMap();
            configuration.CreateMap<ProposedActionCommunicateDto, ProposedActionCommunicate>().ReverseMap();
            configuration.CreateMap<CreateOrEditRCAProposedDto, RCAProposed>().ReverseMap();
            configuration.CreateMap<RCAProposedDto, RCAProposed>().ReverseMap();
            configuration.CreateMap<CreateOrEditCorrectiveActionCommunicateDto, CorrectiveActionCommunicate>().ReverseMap();
            configuration.CreateMap<CorrectiveActionCommunicateDto, CorrectiveActionCommunicate>().ReverseMap();
            configuration.CreateMap<CreateOrEditCorrectiveActionDto, CorrectiveAction>().ReverseMap();
            configuration.CreateMap<CorrectiveActionDto, CorrectiveAction>().ReverseMap();
            configuration.CreateMap<CreateOrEditNCSourceDto, NCSource>().ReverseMap();
            configuration.CreateMap<NCSourceDto, NCSource>().ReverseMap();
            configuration.CreateMap<CreateOrEditTesterDto, Tester>().ReverseMap();
            configuration.CreateMap<TesterDto, Tester>().ReverseMap();
            configuration.CreateMap<CreateOrEditRiskHazardResponsibiltyDto, RiskHazardResponsibilty>().ReverseMap();
            configuration.CreateMap<RiskHazardResponsibiltyDto, RiskHazardResponsibilty>().ReverseMap();
            configuration.CreateMap<CreateOrEditHazardResponsibilityDto, HazardResponsibility>().ReverseMap();
            configuration.CreateMap<HazardResponsibilityDto, HazardResponsibility>().ReverseMap();
            configuration.CreateMap<CreateOrEditRiskMitigationDto, RiskMitigation>().ReverseMap();
            configuration.CreateMap<RiskMitigationDto, RiskMitigation>().ReverseMap();
            configuration.CreateMap<CreateOrEditRiskHazardDto, RiskHazard>().ReverseMap();
            configuration.CreateMap<RiskHazardDto, RiskHazard>().ReverseMap();
            configuration.CreateMap<CreateOrEditRiskTypeDto, RiskType>().ReverseMap();
            configuration.CreateMap<RiskTypeDto, RiskType>().ReverseMap();
            configuration.CreateMap<CreateOrEditRiskImpactDto, RiskImpact>().ReverseMap();
            configuration.CreateMap<RiskImpactDto, RiskImpact>().ReverseMap();
            configuration.CreateMap<CreateOrEditRiskActivityDto, RiskActivity>().ReverseMap();
            configuration.CreateMap<RiskActivityDto, RiskActivity>().ReverseMap();
            configuration.CreateMap<CreateOrEditRiskDto, Risk>().ReverseMap();
            configuration.CreateMap<RiskDto, Risk>().ReverseMap();
            configuration.CreateMap<CreateOrEditLegendKeyDto, LegendKey>().ReverseMap();
            configuration.CreateMap<LegendKeyDto, LegendKey>().ReverseMap();
            configuration.CreateMap<CreateOrEditConsequenceDto, Consequence>().ReverseMap();
            configuration.CreateMap<ConsequenceDto, Consequence>().ReverseMap();
            configuration.CreateMap<CreateOrEditLikelihoodDto, Likelihood>().ReverseMap();
            configuration.CreateMap<LikelihoodDto, Likelihood>().ReverseMap();
            configuration.CreateMap<CreateOrEditWeekdayDto, Weekday>().ReverseMap();
            configuration.CreateMap<WeekdayDto, Weekday>().ReverseMap();
            configuration.CreateMap<CreateOrEditProjectBudgetDto, ProjectBudget>().ReverseMap();
            configuration.CreateMap<ProjectBudgetDto, ProjectBudget>().ReverseMap();
            configuration.CreateMap<CreateOrEditRequiredResouseDto, RequiredResouse>().ReverseMap();
            configuration.CreateMap<RequiredResouseDto, RequiredResouse>().ReverseMap();
            configuration.CreateMap<CreateOrEditGoalDto, Goal>().ReverseMap();
            configuration.CreateMap<GoalDto, Goal>().ReverseMap();
            configuration.CreateMap<CreateOrEditProjectResourceDto, ProjectResource>().ReverseMap();
            configuration.CreateMap<ProjectResourceDto, ProjectResource>().ReverseMap();
            configuration.CreateMap<CreateOrEditProjectGoalDto, ProjectGoal>().ReverseMap();
            configuration.CreateMap<ProjectGoalDto, ProjectGoal>().ReverseMap();
            configuration.CreateMap<CreateOrEditProjectSubTypeDto, ProjectSubType>().ReverseMap();
            configuration.CreateMap<ProjectSubTypeDto, ProjectSubType>().ReverseMap();
            configuration.CreateMap<CreateOrEditProjectTypeDto, ProjectType>().ReverseMap();
            configuration.CreateMap<ProjectTypeDto, ProjectType>().ReverseMap();
            configuration.CreateMap<CreateOrEditImprovementProjectDto, ImprovementProject>().ReverseMap();
            configuration.CreateMap<ImprovementProjectDto, ImprovementProject>().ReverseMap();
            configuration.CreateMap<CreateOrEditApplicationCommentsDto, ApplicationComments>().ReverseMap();
            configuration.CreateMap<ApplicationCommentsDto, ApplicationComments>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblTeamMemberDto, TblTeamMember>().ReverseMap();
            configuration.CreateMap<TblTeamMemberDto, TblTeamMember>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblTeamDto, TblTeam>().ReverseMap();
            configuration.CreateMap<TblTeamDto, TblTeam>().ReverseMap();
            configuration.CreateMap<CreateOrEditKeyResultDto, KeyResult>().ReverseMap();
            configuration.CreateMap<KeyResultDto, KeyResult>().ReverseMap();
            configuration.CreateMap<CreateOrEditQuarterDto, Quarter>().ReverseMap();
            configuration.CreateMap<QuarterDto, Quarter>().ReverseMap();
            configuration.CreateMap<CreateOrEditTaskAssigneeDto, TaskAssignee>().ReverseMap();
            configuration.CreateMap<TaskAssigneeDto, TaskAssignee>().ReverseMap();
            configuration.CreateMap<CreateOrEditTodolistDto, Todolist>().ReverseMap();
            configuration.CreateMap<TodolistDto, Todolist>().ReverseMap();
            configuration.CreateMap<CreateOrEditMeetingAttendeeDto, MeetingAttendee>().ReverseMap();
            configuration.CreateMap<MeetingAttendeeDto, MeetingAttendee>().ReverseMap();
            configuration.CreateMap<CreateOrEditAuditQuestionDto, AuditQuestion>().ReverseMap();
            configuration.CreateMap<AuditQuestionDto, AuditQuestion>().ReverseMap();
            configuration.CreateMap<CreateOrEditObjectiveHintDto, ObjectiveHint>().ReverseMap();
            configuration.CreateMap<ObjectiveHintDto, ObjectiveHint>().ReverseMap();
            configuration.CreateMap<CreateOrEditIncidentCollaborationDto, IncidentCollaboration>().ReverseMap();
            configuration.CreateMap<IncidentCollaborationDto, IncidentCollaboration>().ReverseMap();
            configuration.CreateMap<CreateOrEditIncidentCommentDto, IncidentComment>().ReverseMap();
            configuration.CreateMap<IncidentCommentDto, IncidentComment>().ReverseMap();
            configuration.CreateMap<CreateOrEditIncidentDto, Incident>().ReverseMap();
            configuration.CreateMap<IncidentDto, Incident>().ReverseMap();
            configuration.CreateMap<CreateOrEditIncidentCategoryDto, IncidentCategory>().ReverseMap();
            configuration.CreateMap<IncidentCategoryDto, IncidentCategory>().ReverseMap();
            configuration.CreateMap<CreateOrEditInterestedPartyIssueDto, InterestedPartyIssue>().ReverseMap();
            configuration.CreateMap<InterestedPartyIssueDto, InterestedPartyIssue>().ReverseMap();
            configuration.CreateMap<CreateOrEditInterestedPartyDto, InterestedParty>().ReverseMap();
            configuration.CreateMap<InterestedPartyDto, InterestedParty>().ReverseMap();
            configuration.CreateMap<CreateOrEditExternalIssueNegativeImpactDto, ExternalIssueNegativeImpact>().ReverseMap();
            configuration.CreateMap<ExternalIssueNegativeImpactDto, ExternalIssueNegativeImpact>().ReverseMap();
            configuration.CreateMap<CreateOrEditExternalIssuePositiveImpactDto, ExternalIssuePositiveImpact>().ReverseMap();
            configuration.CreateMap<ExternalIssuePositiveImpactDto, ExternalIssuePositiveImpact>().ReverseMap();
            configuration.CreateMap<CreateOrEditInternalIssueNegativeImpactDto, InternalIssueNegativeImpact>().ReverseMap();
            configuration.CreateMap<InternalIssueNegativeImpactDto, InternalIssueNegativeImpact>().ReverseMap();
            configuration.CreateMap<CreateOrEditInternalIssuePositiveImpactDto, InternalIssuePositiveImpact>().ReverseMap();
            configuration.CreateMap<InternalIssuePositiveImpactDto, InternalIssuePositiveImpact>().ReverseMap();
            configuration.CreateMap<CreateOrEditContextOfOrganizationDto, ContextOfOrganization>().ReverseMap();
            configuration.CreateMap<ContextOfOrganizationDto, ContextOfOrganization>().ReverseMap();
            configuration.CreateMap<CreateOrEditObjectiveResponsibilityDto, ObjectiveResponsibility>().ReverseMap();
            configuration.CreateMap<ObjectiveResponsibilityDto, ObjectiveResponsibility>().ReverseMap();
            configuration.CreateMap<CreateOrEditInternalAuditPlanChecklistDto, InternalAuditPlanChecklist>().ReverseMap();
            configuration.CreateMap<InternalAuditPlanChecklistDto, InternalAuditPlanChecklist>().ReverseMap();
            configuration.CreateMap<CreateOrEditChecklistDetailDto, ChecklistDetail>().ReverseMap();
            configuration.CreateMap<ChecklistDetailDto, ChecklistDetail>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblITAssetRegisterDto, TblITAssetRegister>().ReverseMap();
            configuration.CreateMap<TblITAssetRegisterDto, TblITAssetRegister>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblQMSBreakdownCategoryDto, TblQMSBreakdownCategory>().ReverseMap();
            configuration.CreateMap<TblQMSBreakdownCategoryDto, TblQMSBreakdownCategory>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblQMSIncomingMaterialCategoryDto, TblQMSIncomingMaterialCategory>().ReverseMap();
            configuration.CreateMap<TblQMSIncomingMaterialCategoryDto, TblQMSIncomingMaterialCategory>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblQMSChangeTypeDto, TblQMSChangeType>().ReverseMap();
            configuration.CreateMap<TblQMSChangeTypeDto, TblQMSChangeType>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblQMSProductCategoryDto, TblQMSProductCategory>().ReverseMap();
            configuration.CreateMap<TblQMSProductCategoryDto, TblQMSProductCategory>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblQMSIssueTypeDto, TblQMSIssueType>().ReverseMap();
            configuration.CreateMap<TblQMSIssueTypeDto, TblQMSIssueType>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblQMSIssueCategoryDto, TblQMSIssueCategory>().ReverseMap();
            configuration.CreateMap<TblQMSIssueCategoryDto, TblQMSIssueCategory>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblQMSMediaTypeDto, TblQMSMediaType>().ReverseMap();
            configuration.CreateMap<TblQMSMediaTypeDto, TblQMSMediaType>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblQMSDocumentTypeDto, TblQMSDocumentType>().ReverseMap();
            configuration.CreateMap<TblQMSDocumentTypeDto, TblQMSDocumentType>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblQMSDocumentCategoryDto, TblQMSDocumentCategory>().ReverseMap();
            configuration.CreateMap<TblQMSDocumentCategoryDto, TblQMSDocumentCategory>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblQMSDisposalMethodDto, TblQMSDisposalMethod>().ReverseMap();
            configuration.CreateMap<TblQMSDisposalMethodDto, TblQMSDisposalMethod>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblQMSAuditTypeDto, TblQMSAuditType>().ReverseMap();
            configuration.CreateMap<TblQMSAuditTypeDto, TblQMSAuditType>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblQMSAuditCriteriaDto, TblQMSAuditCriteria>().ReverseMap();
            configuration.CreateMap<TblQMSAuditCriteriaDto, TblQMSAuditCriteria>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEHazardSituationDto, TblHSEHazardSituation>().ReverseMap();
            configuration.CreateMap<TblHSEHazardSituationDto, TblHSEHazardSituation>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEHazardSourceDto, TblHSEHazardSource>().ReverseMap();
            configuration.CreateMap<TblHSEHazardSourceDto, TblHSEHazardSource>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEHazardConditionDto, TblHSEHazardCondition>().ReverseMap();
            configuration.CreateMap<TblHSEHazardConditionDto, TblHSEHazardCondition>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEOperationControlTypeDto, TblHSEOperationControlType>().ReverseMap();
            configuration.CreateMap<TblHSEOperationControlTypeDto, TblHSEOperationControlType>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEProposedControlTypeDto, TblHSEProposedControlType>().ReverseMap();
            configuration.CreateMap<TblHSEProposedControlTypeDto, TblHSEProposedControlType>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEHazardSubCategoryDto, TblHSEHazardSubCategory>().ReverseMap();
            configuration.CreateMap<TblHSEHazardSubCategoryDto, TblHSEHazardSubCategory>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEHazardCategoryDto, TblHSEHazardCategory>().ReverseMap();
            configuration.CreateMap<TblHSEHazardCategoryDto, TblHSEHazardCategory>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEAspectSituationDto, TblHSEAspectSituation>().ReverseMap();
            configuration.CreateMap<TblHSEAspectSituationDto, TblHSEAspectSituation>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEAspectSourceDto, TblHSEAspectSource>().ReverseMap();
            configuration.CreateMap<TblHSEAspectSourceDto, TblHSEAspectSource>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEAspectConditionDto, TblHSEAspectCondition>().ReverseMap();
            configuration.CreateMap<TblHSEAspectConditionDto, TblHSEAspectCondition>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEEnvironmentalImpactDto, TblHSEEnvironmentalImpact>().ReverseMap();
            configuration.CreateMap<TblHSEEnvironmentalImpactDto, TblHSEEnvironmentalImpact>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEEnvironmentalAspectDto, TblHSEEnvironmentalAspect>().ReverseMap();
            configuration.CreateMap<TblHSEEnvironmentalAspectDto, TblHSEEnvironmentalAspect>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEHealthRiskDto, TblHSEHealthRisk>().ReverseMap();
            configuration.CreateMap<TblHSEHealthRiskDto, TblHSEHealthRisk>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSESolidWasteTypeDto, TblHSESolidWasteType>().ReverseMap();
            configuration.CreateMap<TblHSESolidWasteTypeDto, TblHSESolidWasteType>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSESolidWasteUnitDto, TblHSESolidWasteUnit>().ReverseMap();
            configuration.CreateMap<TblHSESolidWasteUnitDto, TblHSESolidWasteUnit>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEWaterWasteUnitDto, TblHSEWaterWasteUnit>().ReverseMap();
            configuration.CreateMap<TblHSEWaterWasteUnitDto, TblHSEWaterWasteUnit>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEWaterWasteAdditionalControlDto, TblHSEWaterWasteAdditionalControl>().ReverseMap();
            configuration.CreateMap<TblHSEWaterWasteAdditionalControlDto, TblHSEWaterWasteAdditionalControl>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEWaterWasteCompositionDto, TblHSEWaterWasteComposition>().ReverseMap();
            configuration.CreateMap<TblHSEWaterWasteCompositionDto, TblHSEWaterWasteComposition>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEAirEmissionUnitDto, TblHSEAirEmissionUnit>().ReverseMap();
            configuration.CreateMap<TblHSEAirEmissionUnitDto, TblHSEAirEmissionUnit>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEAirEmissionAdditionalControlDto, TblHSEAirEmissionAdditionalControl>().ReverseMap();
            configuration.CreateMap<TblHSEAirEmissionAdditionalControlDto, TblHSEAirEmissionAdditionalControl>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEAirEmissionCompositionDto, TblHSEAirEmissionComposition>().ReverseMap();
            configuration.CreateMap<TblHSEAirEmissionCompositionDto, TblHSEAirEmissionComposition>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEWorkPermitStatusDto, TblHSEWorkPermitStatus>().ReverseMap();
            configuration.CreateMap<TblHSEWorkPermitStatusDto, TblHSEWorkPermitStatus>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEEmergencyResponseTeamDto, TblHSEEmergencyResponseTeam>().ReverseMap();
            configuration.CreateMap<TblHSEEmergencyResponseTeamDto, TblHSEEmergencyResponseTeam>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEEmergencyContactListDto, TblHSEEmergencyContactList>().ReverseMap();
            configuration.CreateMap<TblHSEEmergencyContactListDto, TblHSEEmergencyContactList>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEIncidentCategoryDto, TblHSEIncidentCategory>().ReverseMap();
            configuration.CreateMap<TblHSEIncidentCategoryDto, TblHSEIncidentCategory>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEMSDSTypeDto, TblHSEMSDSType>().ReverseMap();
            configuration.CreateMap<TblHSEMSDSTypeDto, TblHSEMSDSType>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSESpecialInstructionDto, TblHSESpecialInstruction>().ReverseMap();
            configuration.CreateMap<TblHSESpecialInstructionDto, TblHSESpecialInstruction>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEWorkPermitTypeDto, TblHSEWorkPermitType>().ReverseMap();
            configuration.CreateMap<TblHSEWorkPermitTypeDto, TblHSEWorkPermitType>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEEmployeeCategoryDto, TblHSEEmployeeCategory>().ReverseMap();
            configuration.CreateMap<TblHSEEmployeeCategoryDto, TblHSEEmployeeCategory>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEEmergencyControlTypeDto, TblHSEEmergencyControlType>().ReverseMap();
            configuration.CreateMap<TblHSEEmergencyControlTypeDto, TblHSEEmergencyControlType>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEEmergencyTypeDto, TblHSEEmergencyType>().ReverseMap();
            configuration.CreateMap<TblHSEEmergencyTypeDto, TblHSEEmergencyType>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEEmergencyImpactMagnitudeDto, TblHSEEmergencyImpactMagnitude>().ReverseMap();
            configuration.CreateMap<TblHSEEmergencyImpactMagnitudeDto, TblHSEEmergencyImpactMagnitude>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEEmergencyProbableOccurrenceDto, TblHSEEmergencyProbableOccurrence>().ReverseMap();
            configuration.CreateMap<TblHSEEmergencyProbableOccurrenceDto, TblHSEEmergencyProbableOccurrence>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEEmergencyProbableConsequenceDto, TblHSEEmergencyProbableConsequence>().ReverseMap();
            configuration.CreateMap<TblHSEEmergencyProbableConsequenceDto, TblHSEEmergencyProbableConsequence>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblHSEEmergencyContactCategoryDto, TblHSEEmergencyContactCategory>().ReverseMap();
            configuration.CreateMap<TblHSEEmergencyContactCategoryDto, TblHSEEmergencyContactCategory>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblFSCompositionUnitDto, TblFSCompositionUnit>().ReverseMap();
            configuration.CreateMap<TblFSCompositionUnitDto, TblFSCompositionUnit>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblFSConditionDto, TblFSCondition>().ReverseMap();
            configuration.CreateMap<TblFSConditionDto, TblFSCondition>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblFSItemDto, TblFSItem>().ReverseMap();
            configuration.CreateMap<TblFSItemDto, TblFSItem>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblPreRequisiteProgramDto, TblPreRequisiteProgram>().ReverseMap();
            configuration.CreateMap<TblPreRequisiteProgramDto, TblPreRequisiteProgram>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblPostOperationalCheckDto, TblPostOperationalCheck>().ReverseMap();
            configuration.CreateMap<TblPostOperationalCheckDto, TblPostOperationalCheck>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblPreOperationalCheckDto, TblPreOperationalCheck>().ReverseMap();
            configuration.CreateMap<TblPreOperationalCheckDto, TblPreOperationalCheck>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblFSPRPCategoryDto, TblFSPRPCategory>().ReverseMap();
            configuration.CreateMap<TblFSPRPCategoryDto, TblFSPRPCategory>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblFSUnitDto, TblFSUnit>().ReverseMap();
            configuration.CreateMap<TblFSUnitDto, TblFSUnit>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblITIncidentSubCategoryDto, TblITIncidentSubCategory>().ReverseMap();
            configuration.CreateMap<TblITIncidentSubCategoryDto, TblITIncidentSubCategory>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblITAssetSubCategoryDto, TblITAssetSubCategory>().ReverseMap();
            configuration.CreateMap<TblITAssetSubCategoryDto, TblITAssetSubCategory>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblITAssetCategoryDto, TblITAssetCategory>().ReverseMap();
            configuration.CreateMap<TblITAssetCategoryDto, TblITAssetCategory>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblITIncidentCategoryDto, TblITIncidentCategory>().ReverseMap();
            configuration.CreateMap<TblITIncidentCategoryDto, TblITIncidentCategory>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblAssetSubCategoryDto, TblAssetSubCategory>().ReverseMap();
            configuration.CreateMap<TblAssetSubCategoryDto, TblAssetSubCategory>().ReverseMap();
            configuration.CreateMap<CreateOrEditTblAssetCategoryDto, TblAssetCategory>().ReverseMap();
            configuration.CreateMap<TblAssetCategoryDto, TblAssetCategory>().ReverseMap();
            configuration.CreateMap<CreateOrEditUserDesignationDto, UserDesignation>().ReverseMap();
            configuration.CreateMap<UserDesignationDto, UserDesignation>().ReverseMap();
            configuration.CreateMap<CreateOrEditInternalIssueImpactDto, InternalIssueImpact>().ReverseMap();
            configuration.CreateMap<InternalIssueImpactDto, InternalIssueImpact>().ReverseMap();
            configuration.CreateMap<CreateOrEditInternalIssueDto, InternalIssue>().ReverseMap();
            configuration.CreateMap<InternalIssueDto, InternalIssue>().ReverseMap();
            configuration.CreateMap<CreateOrEditExternalIssueImpactDto, ExternalIssueImpact>().ReverseMap();
            configuration.CreateMap<ExternalIssueImpactDto, ExternalIssueImpact>().ReverseMap();
            configuration.CreateMap<CreateOrEditExternalIssueDto, ExternalIssue>().ReverseMap();
            configuration.CreateMap<ExternalIssueDto, ExternalIssue>().ReverseMap();
            configuration.CreateMap<CreateOrEditContextImpactDto, ContextImpact>().ReverseMap();
            configuration.CreateMap<ContextImpactDto, ContextImpact>().ReverseMap();
            configuration.CreateMap<CreateOrEditContextIssueDto, ContextIssue>().ReverseMap();
            configuration.CreateMap<ContextIssueDto, ContextIssue>().ReverseMap();
            configuration.CreateMap<CreateOrEditIssueCategoryDto, IssueCategory>().ReverseMap();
            configuration.CreateMap<IssueCategoryDto, IssueCategory>().ReverseMap();
            configuration.CreateMap<CreateOrEditIssueTypeDto, IssueType>().ReverseMap();
            configuration.CreateMap<IssueTypeDto, IssueType>().ReverseMap();
            configuration.CreateMap<CreateOrEditEquipmentDto, Equipment>().ReverseMap();
            configuration.CreateMap<EquipmentDto, Equipment>().ReverseMap();
            configuration.CreateMap<CreateOrEditAssetTypeDto, AssetType>().ReverseMap();
            configuration.CreateMap<AssetTypeDto, AssetType>().ReverseMap();
            configuration.CreateMap<CreateOrEditCalibrationDto, Calibration>().ReverseMap();
            configuration.CreateMap<CalibrationDto, Calibration>().ReverseMap();
            configuration.CreateMap<CreateOrEditFollowUpDto, FollowUp>().ReverseMap();
            configuration.CreateMap<FollowUpDto, FollowUp>().ReverseMap();
            configuration.CreateMap<CreateOrEditActionPlanResposibilityDto, ActionPlanResposibility>().ReverseMap();
            configuration.CreateMap<ActionPlanResposibilityDto, ActionPlanResposibility>().ReverseMap();
            configuration.CreateMap<CreateOrEditActionPlanDto, ActionPlan>().ReverseMap();
            configuration.CreateMap<ActionPlanDto, ActionPlan>().ReverseMap();
            configuration.CreateMap<CreateOrEditObjectiveDto, Objective>().ReverseMap();
            configuration.CreateMap<ObjectiveDto, Objective>().ReverseMap();
            configuration.CreateMap<CreateOrEditLTMonitoringFrequencyDto, LTMonitoringFrequency>().ReverseMap();
            configuration.CreateMap<LTMonitoringFrequencyDto, LTMonitoringFrequency>().ReverseMap();
            configuration.CreateMap<CreateOrEditLTProcessDto, LTProcess>().ReverseMap();
            configuration.CreateMap<LTProcessDto, LTProcess>().ReverseMap();
            configuration.CreateMap<CreateOrEditObjectiveLevelDto, ObjectiveLevel>().ReverseMap();
            configuration.CreateMap<ObjectiveLevelDto, ObjectiveLevel>().ReverseMap();
            configuration.CreateMap<CreateOrEditDocumentChangeRightDto, DocumentChangeRight>().ReverseMap();
            configuration.CreateMap<DocumentChangeRightDto, DocumentChangeRight>().ReverseMap();
            configuration.CreateMap<CreateOrEditDocumentViewRightDto, DocumentViewRight>().ReverseMap();
            configuration.CreateMap<DocumentViewRightDto, DocumentViewRight>().ReverseMap();
            configuration.CreateMap<CreateOrEditDocumentFlowLineDto, DocumentFlowLine>().ReverseMap();
            configuration.CreateMap<DocumentFlowLineDto, DocumentFlowLine>().ReverseMap();
            configuration.CreateMap<CreateOrEditDocumentManagementReviewerDto, DocumentManagementReviewer>().ReverseMap();
            configuration.CreateMap<DocumentManagementReviewerDto, DocumentManagementReviewer>().ReverseMap();
            configuration.CreateMap<CreateOrEditAgendaTaskDto, AgendaTask>().ReverseMap();
            configuration.CreateMap<AgendaTaskDto, AgendaTask>().ReverseMap();
            configuration.CreateMap<CreateOrEditAgendaMinuteDto, AgendaMinute>().ReverseMap();
            configuration.CreateMap<AgendaMinuteDto, AgendaMinute>().ReverseMap();
            configuration.CreateMap<CreateOrEditManagementReviewParticipantDto, ManagementReviewParticipant>().ReverseMap();
            configuration.CreateMap<ManagementReviewParticipantDto, ManagementReviewParticipant>().ReverseMap();
            configuration.CreateMap<CreateOrEditManagementReviewAgendaDto, ManagementReviewAgenda>().ReverseMap();
            configuration.CreateMap<ManagementReviewAgendaDto, ManagementReviewAgenda>().ReverseMap();
            configuration.CreateMap<CreateOrEditManagementReviewDto, ManagementReview>().ReverseMap();
            configuration.CreateMap<ManagementReviewDto, ManagementReview>().ReverseMap();
            configuration.CreateMap<CreateOrEditChecklistSubClauseDto, ChecklistSubClause>().ReverseMap();
            configuration.CreateMap<ChecklistSubClauseDto, ChecklistSubClause>().ReverseMap();
            configuration.CreateMap<CreateOrEditManagementSystemTypeDto, ManagementSystemType>().ReverseMap();
            configuration.CreateMap<ManagementSystemTypeDto, ManagementSystemType>().ReverseMap();
            configuration.CreateMap<CreateOrEditOrganizationProcessDto, OrganizationProcess>().ReverseMap();
            configuration.CreateMap<OrganizationProcessDto, OrganizationProcess>().ReverseMap();
            configuration.CreateMap<CreateOrEditChecklistQuestionOrganizationProcessDto, ChecklistQuestionOrganizationProcess>().ReverseMap();
            configuration.CreateMap<ChecklistQuestionOrganizationProcessDto, ChecklistQuestionOrganizationProcess>().ReverseMap();
            configuration.CreateMap<CreateOrEditChecklistQuestionDto, ChecklistQuestion>().ReverseMap();
            configuration.CreateMap<ChecklistQuestionDto, ChecklistQuestion>().ReverseMap();
            configuration.CreateMap<CreateOrEditChecklistMasterDto, ChecklistMaster>().ReverseMap();
            configuration.CreateMap<ChecklistMasterDto, ChecklistMaster>().ReverseMap();
            configuration.CreateMap<CreateOrEditDocumentManagementDto, DocumentManagement>().ReverseMap();
            configuration.CreateMap<DocumentManagementDto, DocumentManagement>().ReverseMap();
            configuration.CreateMap<CreateOrEditDisposalMethodDto, DisposalMethod>().ReverseMap();
            configuration.CreateMap<DisposalMethodDto, DisposalMethod>().ReverseMap();
            configuration.CreateMap<CreateOrEditMediaTypeDto, MediaType>().ReverseMap();
            configuration.CreateMap<MediaTypeDto, MediaType>().ReverseMap();
            configuration.CreateMap<CreateOrEditDocumentCategoryDto, DocumentCategory>().ReverseMap();
            configuration.CreateMap<DocumentCategoryDto, DocumentCategory>().ReverseMap();
            configuration.CreateMap<CreateOrEditDocumentTypeDto, DocumentType>().ReverseMap();
            configuration.CreateMap<DocumentTypeDto, DocumentType>().ReverseMap();
            configuration.CreateMap<CreateOrEditInternalAuditActivityAuditTeamDto, InternalAuditActivityAuditTeam>().ReverseMap();
            configuration.CreateMap<InternalAuditActivityAuditTeamDto, InternalAuditActivityAuditTeam>().ReverseMap();
            configuration.CreateMap<CreateOrEditInternalAuditActivityAuditorDto, InternalAuditActivityAuditor>().ReverseMap();
            configuration.CreateMap<InternalAuditActivityAuditorDto, InternalAuditActivityAuditor>().ReverseMap();
            configuration.CreateMap<CreateOrEditInternalAuditActivityDto, InternalAuditActivity>().ReverseMap();
            configuration.CreateMap<InternalAuditActivityDto, InternalAuditActivity>().ReverseMap();
            configuration.CreateMap<CreateOrEditInternalAuditPlanAuditTeamDto, InternalAuditPlanAuditTeam>().ReverseMap();
            configuration.CreateMap<InternalAuditPlanAuditTeamDto, InternalAuditPlanAuditTeam>().ReverseMap();
            configuration.CreateMap<CreateOrEditInternalAuditPlanAuditorDto, InternalAuditPlanAuditor>().ReverseMap();
            configuration.CreateMap<InternalAuditPlanAuditorDto, InternalAuditPlanAuditor>().ReverseMap();
            configuration.CreateMap<CreateOrEditInternalAuditPlanDto, InternalAuditPlan>().ReverseMap();
            configuration.CreateMap<InternalAuditPlanDto, InternalAuditPlan>().ReverseMap();
            configuration.CreateMap<CreateOrEditInternalAuditScheduleAuditCriteriasDto, InternalAuditScheduleAuditCriterias>().ReverseMap();
            configuration.CreateMap<InternalAuditScheduleAuditCriteriasDto, InternalAuditScheduleAuditCriterias>().ReverseMap();
            configuration.CreateMap<CreateOrEditInternalAuditScheduleDepartmentsDto, InternalAuditScheduleDepartments>().ReverseMap();
            configuration.CreateMap<InternalAuditScheduleDepartmentsDto, InternalAuditScheduleDepartments>().ReverseMap();
            configuration.CreateMap<CreateOrEditMeetingAgendaDto, MeetingAgendas>().ReverseMap();
            configuration.CreateMap<MeetingAgendaDto, MeetingAgendas>().ReverseMap();
            configuration.CreateMap<CreateOrEditInternalAuditScheduleDto, InternalAuditSchedule>().ReverseMap();
            configuration.CreateMap<InternalAuditScheduleDto, InternalAuditSchedule>().ReverseMap();
            configuration.CreateMap<CreateOrEditLTMeetingTypeDto, LTMeetingType>().ReverseMap();
            configuration.CreateMap<LTMeetingTypeDto, LTMeetingType>().ReverseMap();
            configuration.CreateMap<CreateOrEditLTAuditCriteriaDto, LTAuditCriteria>().ReverseMap();
            configuration.CreateMap<LTAuditCriteriaDto, LTAuditCriteria>().ReverseMap();
            configuration.CreateMap<CreateOrEditLTAuditTypeDto, LTAuditType>().ReverseMap();
            configuration.CreateMap<LTAuditTypeDto, LTAuditType>().ReverseMap();
            configuration.CreateMap<CreateOrEditLTDesignationDto, LTDesignation>().ReverseMap();
            configuration.CreateMap<LTDesignationDto, LTDesignation>().ReverseMap();
                     
           
            //Inputs
            configuration.CreateMap<CheckboxInputType, FeatureInputTypeDto>();
            configuration.CreateMap<SingleLineStringInputType, FeatureInputTypeDto>();
            configuration.CreateMap<ComboboxInputType, FeatureInputTypeDto>();
            configuration.CreateMap<IInputType, FeatureInputTypeDto>()
                .Include<CheckboxInputType, FeatureInputTypeDto>()
                .Include<SingleLineStringInputType, FeatureInputTypeDto>()
                .Include<ComboboxInputType, FeatureInputTypeDto>();
            configuration.CreateMap<StaticLocalizableComboboxItemSource, LocalizableComboboxItemSourceDto>();
            configuration.CreateMap<ILocalizableComboboxItemSource, LocalizableComboboxItemSourceDto>()
                .Include<StaticLocalizableComboboxItemSource, LocalizableComboboxItemSourceDto>();
            configuration.CreateMap<LocalizableComboboxItem, LocalizableComboboxItemDto>();
            configuration.CreateMap<ILocalizableComboboxItem, LocalizableComboboxItemDto>()
                .Include<LocalizableComboboxItem, LocalizableComboboxItemDto>();

            //Chat
            configuration.CreateMap<ChatMessage, ChatMessageDto>();
            configuration.CreateMap<ChatMessage, ChatMessageExportDto>();

            //Feature
            configuration.CreateMap<FlatFeatureSelectDto, Feature>().ReverseMap();
            configuration.CreateMap<Feature, FlatFeatureDto>();

            //Role
            configuration.CreateMap<RoleEditDto, Role>().ReverseMap();
            configuration.CreateMap<Role, RoleListDto>();
            configuration.CreateMap<UserRole, UserListRoleDto>();

            //Edition
            configuration.CreateMap<EditionEditDto, SubscribableEdition>().ReverseMap();
            configuration.CreateMap<EditionCreateDto, SubscribableEdition>();
            configuration.CreateMap<EditionSelectDto, SubscribableEdition>().ReverseMap();
            configuration.CreateMap<SubscribableEdition, EditionInfoDto>();

            configuration.CreateMap<Edition, EditionInfoDto>().Include<SubscribableEdition, EditionInfoDto>();

            configuration.CreateMap<SubscribableEdition, EditionListDto>();
            configuration.CreateMap<Edition, EditionEditDto>();
            configuration.CreateMap<Edition, SubscribableEdition>();
            configuration.CreateMap<Edition, EditionSelectDto>();


            //Payment
            configuration.CreateMap<SubscriptionPaymentDto, SubscriptionPayment>().ReverseMap();
            configuration.CreateMap<SubscriptionPaymentListDto, SubscriptionPayment>().ReverseMap();
            configuration.CreateMap<SubscriptionPayment, SubscriptionPaymentInfoDto>();

            //Permission
            configuration.CreateMap<Permission, FlatPermissionDto>();
            configuration.CreateMap<Permission, FlatPermissionWithLevelDto>();

            //Language
            configuration.CreateMap<ApplicationLanguage, ApplicationLanguageEditDto>();
            configuration.CreateMap<ApplicationLanguage, ApplicationLanguageListDto>();
            configuration.CreateMap<NotificationDefinition, NotificationSubscriptionWithDisplayNameDto>();
            configuration.CreateMap<ApplicationLanguage, ApplicationLanguageEditDto>()
                .ForMember(ldto => ldto.IsEnabled, options => options.MapFrom(l => !l.IsDisabled));

            //Tenant
            configuration.CreateMap<Tenant, RecentTenant>();
            configuration.CreateMap<Tenant, TenantLoginInfoDto>();
            configuration.CreateMap<Tenant, TenantListDto>();
            configuration.CreateMap<TenantEditDto, Tenant>().ReverseMap();
            configuration.CreateMap<CurrentTenantInfoDto, Tenant>().ReverseMap();

            //User
            configuration.CreateMap<User, UserEditDto>()
                .ForMember(dto => dto.Password, options => options.Ignore())
                .ReverseMap()
                .ForMember(user => user.Password, options => options.Ignore());
            configuration.CreateMap<User, UserLoginInfoDto>();
            configuration.CreateMap<User, UserListDto>();
            configuration.CreateMap<User, ChatUserDto>();
            configuration.CreateMap<User, OrganizationUnitUserListDto>();
            configuration.CreateMap<Role, OrganizationUnitRoleListDto>();
            configuration.CreateMap<CurrentUserProfileEditDto, User>().ReverseMap();
            configuration.CreateMap<UserLoginAttemptDto, UserLoginAttempt>().ReverseMap();
            configuration.CreateMap<ImportUserDto, User>();

            //AuditLog
            configuration.CreateMap<AuditLog, AuditLogListDto>();
            configuration.CreateMap<EntityChange, EntityChangeListDto>();
            configuration.CreateMap<EntityPropertyChange, EntityPropertyChangeDto>();

            //Friendship
            configuration.CreateMap<Friendship, FriendDto>();
            configuration.CreateMap<FriendCacheItem, FriendDto>();

            //OrganizationUnit
            configuration.CreateMap<OrganizationUnit, OrganizationUnitDto>();

            //Webhooks
            configuration.CreateMap<WebhookSubscription, GetAllSubscriptionsOutput>();
            configuration.CreateMap<WebhookSendAttempt, GetAllSendAttemptsOutput>()
                .ForMember(webhookSendAttemptListDto => webhookSendAttemptListDto.WebhookName,
                    options => options.MapFrom(l => l.WebhookEvent.WebhookName))
                .ForMember(webhookSendAttemptListDto => webhookSendAttemptListDto.Data,
                    options => options.MapFrom(l => l.WebhookEvent.Data));

            configuration.CreateMap<WebhookSendAttempt, GetAllSendAttemptsOfWebhookEventOutput>();

            configuration.CreateMap<DynamicParameter, DynamicParameterDto>().ReverseMap();
            configuration.CreateMap<DynamicParameterValue, DynamicParameterValueDto>().ReverseMap();
            configuration.CreateMap<EntityDynamicParameter, EntityDynamicParameterDto>()
                .ForMember(dto => dto.DynamicParameterName,
                    options => options.MapFrom(entity => entity.DynamicParameter.ParameterName));
            configuration.CreateMap<EntityDynamicParameterDto, EntityDynamicParameter>();

            configuration.CreateMap<EntityDynamicParameterValue, EntityDynamicParameterValueDto>().ReverseMap();
            //User Delegations
            configuration.CreateMap<CreateUserDelegationDto, UserDelegation>();


            /* ADD YOUR OWN CUSTOM AUTOMAPPER MAPPINGS HERE */
        }
    }
}
