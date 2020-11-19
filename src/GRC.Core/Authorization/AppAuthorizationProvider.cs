using Abp.Authorization;
using Abp.Configuration.Startup;
using Abp.Localization;
using Abp.MultiTenancy;

namespace GRC.Authorization
{
    /// <summary>
    /// Application's authorization provider.
    /// Defines permissions for the application.
    /// See <see cref="AppPermissions"/> for all permission names.
    /// </summary>
    public class AppAuthorizationProvider : AuthorizationProvider
    {
        private readonly bool _isMultiTenancyEnabled;

        public AppAuthorizationProvider(bool isMultiTenancyEnabled)
        {
            _isMultiTenancyEnabled = isMultiTenancyEnabled;
        }

        public AppAuthorizationProvider(IMultiTenancyConfig multiTenancyConfig)
        {
            _isMultiTenancyEnabled = multiTenancyConfig.IsEnabled;
        }

        public override void SetPermissions(IPermissionDefinitionContext context)
        {
            //COMMON PERMISSIONS (FOR BOTH OF TENANTS AND HOST)

            var pages = context.GetPermissionOrNull(AppPermissions.Pages) ?? context.CreatePermission(AppPermissions.Pages, L("Pages"));

            var calibrations = pages.CreateChildPermission(AppPermissions.Pages_Calibrations, L("Calibrations"));
            calibrations.CreateChildPermission(AppPermissions.Pages_Calibrations_Create, L("CreateNewCalibration"));
            calibrations.CreateChildPermission(AppPermissions.Pages_Calibrations_Edit, L("EditCalibration"));
            calibrations.CreateChildPermission(AppPermissions.Pages_Calibrations_Delete, L("DeleteCalibration"));



            var followUps = pages.CreateChildPermission(AppPermissions.Pages_FollowUps, L("FollowUps"));
            followUps.CreateChildPermission(AppPermissions.Pages_FollowUps_Create, L("CreateNewFollowUp"));
            followUps.CreateChildPermission(AppPermissions.Pages_FollowUps_Edit, L("EditFollowUp"));
            followUps.CreateChildPermission(AppPermissions.Pages_FollowUps_Delete, L("DeleteFollowUp"));



            var actionPlanResposibilities = pages.CreateChildPermission(AppPermissions.Pages_ActionPlanResposibilities, L("ActionPlanResposibilities"));
            actionPlanResposibilities.CreateChildPermission(AppPermissions.Pages_ActionPlanResposibilities_Create, L("CreateNewActionPlanResposibility"));
            actionPlanResposibilities.CreateChildPermission(AppPermissions.Pages_ActionPlanResposibilities_Edit, L("EditActionPlanResposibility"));
            actionPlanResposibilities.CreateChildPermission(AppPermissions.Pages_ActionPlanResposibilities_Delete, L("DeleteActionPlanResposibility"));



            var actionPlans = pages.CreateChildPermission(AppPermissions.Pages_ActionPlans, L("ActionPlans"));
            actionPlans.CreateChildPermission(AppPermissions.Pages_ActionPlans_Create, L("CreateNewActionPlan"));
            actionPlans.CreateChildPermission(AppPermissions.Pages_ActionPlans_Edit, L("EditActionPlan"));
            actionPlans.CreateChildPermission(AppPermissions.Pages_ActionPlans_Delete, L("DeleteActionPlan"));



            var objectives = pages.CreateChildPermission(AppPermissions.Pages_Objectives, L("Objectives"));
            objectives.CreateChildPermission(AppPermissions.Pages_Objectives_Create, L("CreateNewObjective"));
            objectives.CreateChildPermission(AppPermissions.Pages_Objectives_Edit, L("EditObjective"));
            objectives.CreateChildPermission(AppPermissions.Pages_Objectives_Delete, L("DeleteObjective"));



            var ltMonitoringFrequencies = pages.CreateChildPermission(AppPermissions.Pages_LTMonitoringFrequencies, L("LTMonitoringFrequencies"));
            ltMonitoringFrequencies.CreateChildPermission(AppPermissions.Pages_LTMonitoringFrequencies_Create, L("CreateNewLTMonitoringFrequency"));
            ltMonitoringFrequencies.CreateChildPermission(AppPermissions.Pages_LTMonitoringFrequencies_Edit, L("EditLTMonitoringFrequency"));
            ltMonitoringFrequencies.CreateChildPermission(AppPermissions.Pages_LTMonitoringFrequencies_Delete, L("DeleteLTMonitoringFrequency"));



            var ltProcesses = pages.CreateChildPermission(AppPermissions.Pages_LTProcesses, L("LTProcesses"));
            ltProcesses.CreateChildPermission(AppPermissions.Pages_LTProcesses_Create, L("CreateNewLTProcess"));
            ltProcesses.CreateChildPermission(AppPermissions.Pages_LTProcesses_Edit, L("EditLTProcess"));
            ltProcesses.CreateChildPermission(AppPermissions.Pages_LTProcesses_Delete, L("DeleteLTProcess"));



            var objectiveLevels = pages.CreateChildPermission(AppPermissions.Pages_ObjectiveLevels, L("ObjectiveLevels"));
            objectiveLevels.CreateChildPermission(AppPermissions.Pages_ObjectiveLevels_Create, L("CreateNewObjectiveLevel"));
            objectiveLevels.CreateChildPermission(AppPermissions.Pages_ObjectiveLevels_Edit, L("EditObjectiveLevel"));
            objectiveLevels.CreateChildPermission(AppPermissions.Pages_ObjectiveLevels_Delete, L("DeleteObjectiveLevel"));



            var documentChangeRights = pages.CreateChildPermission(AppPermissions.Pages_DocumentChangeRights, L("DocumentChangeRights"));
            documentChangeRights.CreateChildPermission(AppPermissions.Pages_DocumentChangeRights_Create, L("CreateNewDocumentChangeRight"));
            documentChangeRights.CreateChildPermission(AppPermissions.Pages_DocumentChangeRights_Edit, L("EditDocumentChangeRight"));
            documentChangeRights.CreateChildPermission(AppPermissions.Pages_DocumentChangeRights_Delete, L("DeleteDocumentChangeRight"));



            var documentViewRights = pages.CreateChildPermission(AppPermissions.Pages_DocumentViewRights, L("DocumentViewRights"));
            documentViewRights.CreateChildPermission(AppPermissions.Pages_DocumentViewRights_Create, L("CreateNewDocumentViewRight"));
            documentViewRights.CreateChildPermission(AppPermissions.Pages_DocumentViewRights_Edit, L("EditDocumentViewRight"));
            documentViewRights.CreateChildPermission(AppPermissions.Pages_DocumentViewRights_Delete, L("DeleteDocumentViewRight"));



            var documentFlowLines = pages.CreateChildPermission(AppPermissions.Pages_DocumentFlowLines, L("DocumentFlowLines"));
            documentFlowLines.CreateChildPermission(AppPermissions.Pages_DocumentFlowLines_Create, L("CreateNewDocumentFlowLine"));
            documentFlowLines.CreateChildPermission(AppPermissions.Pages_DocumentFlowLines_Edit, L("EditDocumentFlowLine"));
            documentFlowLines.CreateChildPermission(AppPermissions.Pages_DocumentFlowLines_Delete, L("DeleteDocumentFlowLine"));



            var documentManagementReviewers = pages.CreateChildPermission(AppPermissions.Pages_DocumentManagementReviewers, L("DocumentManagementReviewers"));
            documentManagementReviewers.CreateChildPermission(AppPermissions.Pages_DocumentManagementReviewers_Create, L("CreateNewDocumentManagementReviewer"));
            documentManagementReviewers.CreateChildPermission(AppPermissions.Pages_DocumentManagementReviewers_Edit, L("EditDocumentManagementReviewer"));
            documentManagementReviewers.CreateChildPermission(AppPermissions.Pages_DocumentManagementReviewers_Delete, L("DeleteDocumentManagementReviewer"));



            var agendaTasks = pages.CreateChildPermission(AppPermissions.Pages_AgendaTasks, L("AgendaTasks"));
            agendaTasks.CreateChildPermission(AppPermissions.Pages_AgendaTasks_Create, L("CreateNewAgendaTask"));
            agendaTasks.CreateChildPermission(AppPermissions.Pages_AgendaTasks_Edit, L("EditAgendaTask"));
            agendaTasks.CreateChildPermission(AppPermissions.Pages_AgendaTasks_Delete, L("DeleteAgendaTask"));



            var agendaMinutes = pages.CreateChildPermission(AppPermissions.Pages_AgendaMinutes, L("AgendaMinutes"));
            agendaMinutes.CreateChildPermission(AppPermissions.Pages_AgendaMinutes_Create, L("CreateNewAgendaMinute"));
            agendaMinutes.CreateChildPermission(AppPermissions.Pages_AgendaMinutes_Edit, L("EditAgendaMinute"));
            agendaMinutes.CreateChildPermission(AppPermissions.Pages_AgendaMinutes_Delete, L("DeleteAgendaMinute"));



            var managementReviewParticipants = pages.CreateChildPermission(AppPermissions.Pages_ManagementReviewParticipants, L("ManagementReviewParticipants"));
            managementReviewParticipants.CreateChildPermission(AppPermissions.Pages_ManagementReviewParticipants_Create, L("CreateNewManagementReviewParticipant"));
            managementReviewParticipants.CreateChildPermission(AppPermissions.Pages_ManagementReviewParticipants_Edit, L("EditManagementReviewParticipant"));
            managementReviewParticipants.CreateChildPermission(AppPermissions.Pages_ManagementReviewParticipants_Delete, L("DeleteManagementReviewParticipant"));



            var managementReviewAgendas = pages.CreateChildPermission(AppPermissions.Pages_ManagementReviewAgendas, L("ManagementReviewAgendas"));
            managementReviewAgendas.CreateChildPermission(AppPermissions.Pages_ManagementReviewAgendas_Create, L("CreateNewManagementReviewAgenda"));
            managementReviewAgendas.CreateChildPermission(AppPermissions.Pages_ManagementReviewAgendas_Edit, L("EditManagementReviewAgenda"));
            managementReviewAgendas.CreateChildPermission(AppPermissions.Pages_ManagementReviewAgendas_Delete, L("DeleteManagementReviewAgenda"));



            var managementReviews = pages.CreateChildPermission(AppPermissions.Pages_ManagementReviews, L("ManagementReviews"));
            managementReviews.CreateChildPermission(AppPermissions.Pages_ManagementReviews_Create, L("CreateNewManagementReview"));
            managementReviews.CreateChildPermission(AppPermissions.Pages_ManagementReviews_Edit, L("EditManagementReview"));
            managementReviews.CreateChildPermission(AppPermissions.Pages_ManagementReviews_Delete, L("DeleteManagementReview"));



            var checklistSubClauses = pages.CreateChildPermission(AppPermissions.Pages_ChecklistSubClauses, L("ChecklistSubClauses"));
            checklistSubClauses.CreateChildPermission(AppPermissions.Pages_ChecklistSubClauses_Create, L("CreateNewChecklistSubClause"));
            checklistSubClauses.CreateChildPermission(AppPermissions.Pages_ChecklistSubClauses_Edit, L("EditChecklistSubClause"));
            checklistSubClauses.CreateChildPermission(AppPermissions.Pages_ChecklistSubClauses_Delete, L("DeleteChecklistSubClause"));



            var managementSystemTypes = pages.CreateChildPermission(AppPermissions.Pages_ManagementSystemTypes, L("ManagementSystemTypes"));
            managementSystemTypes.CreateChildPermission(AppPermissions.Pages_ManagementSystemTypes_Create, L("CreateNewManagementSystemType"));
            managementSystemTypes.CreateChildPermission(AppPermissions.Pages_ManagementSystemTypes_Edit, L("EditManagementSystemType"));
            managementSystemTypes.CreateChildPermission(AppPermissions.Pages_ManagementSystemTypes_Delete, L("DeleteManagementSystemType"));



            var organizationProcesses = pages.CreateChildPermission(AppPermissions.Pages_OrganizationProcesses, L("OrganizationProcesses"));
            organizationProcesses.CreateChildPermission(AppPermissions.Pages_OrganizationProcesses_Create, L("CreateNewOrganizationProcess"));
            organizationProcesses.CreateChildPermission(AppPermissions.Pages_OrganizationProcesses_Edit, L("EditOrganizationProcess"));
            organizationProcesses.CreateChildPermission(AppPermissions.Pages_OrganizationProcesses_Delete, L("DeleteOrganizationProcess"));



            var checklistQuestionOrganizationProcesses = pages.CreateChildPermission(AppPermissions.Pages_ChecklistQuestionOrganizationProcesses, L("ChecklistQuestionOrganizationProcesses"));
            checklistQuestionOrganizationProcesses.CreateChildPermission(AppPermissions.Pages_ChecklistQuestionOrganizationProcesses_Create, L("CreateNewChecklistQuestionOrganizationProcess"));
            checklistQuestionOrganizationProcesses.CreateChildPermission(AppPermissions.Pages_ChecklistQuestionOrganizationProcesses_Edit, L("EditChecklistQuestionOrganizationProcess"));
            checklistQuestionOrganizationProcesses.CreateChildPermission(AppPermissions.Pages_ChecklistQuestionOrganizationProcesses_Delete, L("DeleteChecklistQuestionOrganizationProcess"));



            var checklistQuestions = pages.CreateChildPermission(AppPermissions.Pages_ChecklistQuestions, L("ChecklistQuestions"));
            checklistQuestions.CreateChildPermission(AppPermissions.Pages_ChecklistQuestions_Create, L("CreateNewChecklistQuestion"));
            checklistQuestions.CreateChildPermission(AppPermissions.Pages_ChecklistQuestions_Edit, L("EditChecklistQuestion"));
            checklistQuestions.CreateChildPermission(AppPermissions.Pages_ChecklistQuestions_Delete, L("DeleteChecklistQuestion"));



            var checklistMasters = pages.CreateChildPermission(AppPermissions.Pages_ChecklistMasters, L("ChecklistMasters"));
            checklistMasters.CreateChildPermission(AppPermissions.Pages_ChecklistMasters_Create, L("CreateNewChecklistMaster"));
            checklistMasters.CreateChildPermission(AppPermissions.Pages_ChecklistMasters_Edit, L("EditChecklistMaster"));
            checklistMasters.CreateChildPermission(AppPermissions.Pages_ChecklistMasters_Delete, L("DeleteChecklistMaster"));



            var documentManagements = pages.CreateChildPermission(AppPermissions.Pages_DocumentManagements, L("DocumentManagements"));
            documentManagements.CreateChildPermission(AppPermissions.Pages_DocumentManagements_Create, L("CreateNewDocumentManagement"));
            documentManagements.CreateChildPermission(AppPermissions.Pages_DocumentManagements_Edit, L("EditDocumentManagement"));
            documentManagements.CreateChildPermission(AppPermissions.Pages_DocumentManagements_Delete, L("DeleteDocumentManagement"));



            var disposalMethods = pages.CreateChildPermission(AppPermissions.Pages_DisposalMethods, L("DisposalMethods"));
            disposalMethods.CreateChildPermission(AppPermissions.Pages_DisposalMethods_Create, L("CreateNewDisposalMethod"));
            disposalMethods.CreateChildPermission(AppPermissions.Pages_DisposalMethods_Edit, L("EditDisposalMethod"));
            disposalMethods.CreateChildPermission(AppPermissions.Pages_DisposalMethods_Delete, L("DeleteDisposalMethod"));



            var mediaTypes = pages.CreateChildPermission(AppPermissions.Pages_MediaTypes, L("MediaTypes"));
            mediaTypes.CreateChildPermission(AppPermissions.Pages_MediaTypes_Create, L("CreateNewMediaType"));
            mediaTypes.CreateChildPermission(AppPermissions.Pages_MediaTypes_Edit, L("EditMediaType"));
            mediaTypes.CreateChildPermission(AppPermissions.Pages_MediaTypes_Delete, L("DeleteMediaType"));



            var documentCategories = pages.CreateChildPermission(AppPermissions.Pages_DocumentCategories, L("DocumentCategories"));
            documentCategories.CreateChildPermission(AppPermissions.Pages_DocumentCategories_Create, L("CreateNewDocumentCategory"));
            documentCategories.CreateChildPermission(AppPermissions.Pages_DocumentCategories_Edit, L("EditDocumentCategory"));
            documentCategories.CreateChildPermission(AppPermissions.Pages_DocumentCategories_Delete, L("DeleteDocumentCategory"));



            var documentTypes = pages.CreateChildPermission(AppPermissions.Pages_DocumentTypes, L("DocumentTypes"));
            documentTypes.CreateChildPermission(AppPermissions.Pages_DocumentTypes_Create, L("CreateNewDocumentType"));
            documentTypes.CreateChildPermission(AppPermissions.Pages_DocumentTypes_Edit, L("EditDocumentType"));
            documentTypes.CreateChildPermission(AppPermissions.Pages_DocumentTypes_Delete, L("DeleteDocumentType"));



            var internalAuditActivityAuditTeams = pages.CreateChildPermission(AppPermissions.Pages_InternalAuditActivityAuditTeams, L("InternalAuditActivityAuditTeams"));
            internalAuditActivityAuditTeams.CreateChildPermission(AppPermissions.Pages_InternalAuditActivityAuditTeams_Create, L("CreateNewInternalAuditActivityAuditTeam"));
            internalAuditActivityAuditTeams.CreateChildPermission(AppPermissions.Pages_InternalAuditActivityAuditTeams_Edit, L("EditInternalAuditActivityAuditTeam"));
            internalAuditActivityAuditTeams.CreateChildPermission(AppPermissions.Pages_InternalAuditActivityAuditTeams_Delete, L("DeleteInternalAuditActivityAuditTeam"));



            var internalAuditActivityAuditors = pages.CreateChildPermission(AppPermissions.Pages_InternalAuditActivityAuditors, L("InternalAuditActivityAuditors"));
            internalAuditActivityAuditors.CreateChildPermission(AppPermissions.Pages_InternalAuditActivityAuditors_Create, L("CreateNewInternalAuditActivityAuditor"));
            internalAuditActivityAuditors.CreateChildPermission(AppPermissions.Pages_InternalAuditActivityAuditors_Edit, L("EditInternalAuditActivityAuditor"));
            internalAuditActivityAuditors.CreateChildPermission(AppPermissions.Pages_InternalAuditActivityAuditors_Delete, L("DeleteInternalAuditActivityAuditor"));



            var internalAuditActivities = pages.CreateChildPermission(AppPermissions.Pages_InternalAuditActivities, L("InternalAuditActivities"));
            internalAuditActivities.CreateChildPermission(AppPermissions.Pages_InternalAuditActivities_Create, L("CreateNewInternalAuditActivity"));
            internalAuditActivities.CreateChildPermission(AppPermissions.Pages_InternalAuditActivities_Edit, L("EditInternalAuditActivity"));
            internalAuditActivities.CreateChildPermission(AppPermissions.Pages_InternalAuditActivities_Delete, L("DeleteInternalAuditActivity"));



            var internalAuditPlanAuditTeams = pages.CreateChildPermission(AppPermissions.Pages_InternalAuditPlanAuditTeams, L("InternalAuditPlanAuditTeams"));
            internalAuditPlanAuditTeams.CreateChildPermission(AppPermissions.Pages_InternalAuditPlanAuditTeams_Create, L("CreateNewInternalAuditPlanAuditTeam"));
            internalAuditPlanAuditTeams.CreateChildPermission(AppPermissions.Pages_InternalAuditPlanAuditTeams_Edit, L("EditInternalAuditPlanAuditTeam"));
            internalAuditPlanAuditTeams.CreateChildPermission(AppPermissions.Pages_InternalAuditPlanAuditTeams_Delete, L("DeleteInternalAuditPlanAuditTeam"));



            var internalAuditPlanAuditors = pages.CreateChildPermission(AppPermissions.Pages_InternalAuditPlanAuditors, L("InternalAuditPlanAuditors"));
            internalAuditPlanAuditors.CreateChildPermission(AppPermissions.Pages_InternalAuditPlanAuditors_Create, L("CreateNewInternalAuditPlanAuditor"));
            internalAuditPlanAuditors.CreateChildPermission(AppPermissions.Pages_InternalAuditPlanAuditors_Edit, L("EditInternalAuditPlanAuditor"));
            internalAuditPlanAuditors.CreateChildPermission(AppPermissions.Pages_InternalAuditPlanAuditors_Delete, L("DeleteInternalAuditPlanAuditor"));



            var internalAuditPlans = pages.CreateChildPermission(AppPermissions.Pages_InternalAuditPlans, L("InternalAuditPlans"));
            internalAuditPlans.CreateChildPermission(AppPermissions.Pages_InternalAuditPlans_Create, L("CreateNewInternalAuditPlan"));
            internalAuditPlans.CreateChildPermission(AppPermissions.Pages_InternalAuditPlans_Edit, L("EditInternalAuditPlan"));
            internalAuditPlans.CreateChildPermission(AppPermissions.Pages_InternalAuditPlans_Delete, L("DeleteInternalAuditPlan"));



            var internalAuditScheduleAuditCriteriases = pages.CreateChildPermission(AppPermissions.Pages_InternalAuditScheduleAuditCriteriases, L("InternalAuditScheduleAuditCriteriases"));
            internalAuditScheduleAuditCriteriases.CreateChildPermission(AppPermissions.Pages_InternalAuditScheduleAuditCriteriases_Create, L("CreateNewInternalAuditScheduleAuditCriterias"));
            internalAuditScheduleAuditCriteriases.CreateChildPermission(AppPermissions.Pages_InternalAuditScheduleAuditCriteriases_Edit, L("EditInternalAuditScheduleAuditCriterias"));
            internalAuditScheduleAuditCriteriases.CreateChildPermission(AppPermissions.Pages_InternalAuditScheduleAuditCriteriases_Delete, L("DeleteInternalAuditScheduleAuditCriterias"));



            var internalAuditScheduleDepartmentses = pages.CreateChildPermission(AppPermissions.Pages_InternalAuditScheduleDepartmentses, L("InternalAuditScheduleDepartmentses"));
            internalAuditScheduleDepartmentses.CreateChildPermission(AppPermissions.Pages_InternalAuditScheduleDepartmentses_Create, L("CreateNewInternalAuditScheduleDepartments"));
            internalAuditScheduleDepartmentses.CreateChildPermission(AppPermissions.Pages_InternalAuditScheduleDepartmentses_Edit, L("EditInternalAuditScheduleDepartments"));
            internalAuditScheduleDepartmentses.CreateChildPermission(AppPermissions.Pages_InternalAuditScheduleDepartmentses_Delete, L("DeleteInternalAuditScheduleDepartments"));



            var meetingAgendas = pages.CreateChildPermission(AppPermissions.Pages_MeetingAgendas, L("MeetingAgendas"));
            meetingAgendas.CreateChildPermission(AppPermissions.Pages_MeetingAgendas_Create, L("CreateNewMeetingAgenda"));
            meetingAgendas.CreateChildPermission(AppPermissions.Pages_MeetingAgendas_Edit, L("EditMeetingAgenda"));
            meetingAgendas.CreateChildPermission(AppPermissions.Pages_MeetingAgendas_Delete, L("DeleteMeetingAgenda"));



            var internalAuditSchedules = pages.CreateChildPermission(AppPermissions.Pages_InternalAuditSchedules, L("InternalAuditSchedules"));
            internalAuditSchedules.CreateChildPermission(AppPermissions.Pages_InternalAuditSchedules_Create, L("CreateNewInternalAuditSchedule"));
            internalAuditSchedules.CreateChildPermission(AppPermissions.Pages_InternalAuditSchedules_Edit, L("EditInternalAuditSchedule"));
            internalAuditSchedules.CreateChildPermission(AppPermissions.Pages_InternalAuditSchedules_Delete, L("DeleteInternalAuditSchedule"));



            var appmasterresourcetype = pages.CreateChildPermission(AppPermissions.Pages_Appmasterresourcetype, L("Appmasterresourcetype"));
            appmasterresourcetype.CreateChildPermission(AppPermissions.Pages_Appmasterresourcetype_Create, L("CreateNewAppmasterresourcetype"));
            appmasterresourcetype.CreateChildPermission(AppPermissions.Pages_Appmasterresourcetype_Edit, L("EditAppmasterresourcetype"));
            appmasterresourcetype.CreateChildPermission(AppPermissions.Pages_Appmasterresourcetype_Delete, L("DeleteAppmasterresourcetype"));



         



          


            pages.CreateChildPermission(AppPermissions.Pages_DemoUiComponents, L("DemoUiComponents"));

            var administration = pages.CreateChildPermission(AppPermissions.Pages_Administration, L("Administration"));

            var ltMeetingTypes = administration.CreateChildPermission(AppPermissions.Pages_Administration_LTMeetingTypes, L("LTMeetingTypes"));
            ltMeetingTypes.CreateChildPermission(AppPermissions.Pages_Administration_LTMeetingTypes_Create, L("CreateNewLTMeetingType"));
            ltMeetingTypes.CreateChildPermission(AppPermissions.Pages_Administration_LTMeetingTypes_Edit, L("EditLTMeetingType"));
            ltMeetingTypes.CreateChildPermission(AppPermissions.Pages_Administration_LTMeetingTypes_Delete, L("DeleteLTMeetingType"));



            var ltAuditCriterias = administration.CreateChildPermission(AppPermissions.Pages_Administration_LTAuditCriterias, L("LTAuditCriterias"));
            ltAuditCriterias.CreateChildPermission(AppPermissions.Pages_Administration_LTAuditCriterias_Create, L("CreateNewLTAuditCriteria"));
            ltAuditCriterias.CreateChildPermission(AppPermissions.Pages_Administration_LTAuditCriterias_Edit, L("EditLTAuditCriteria"));
            ltAuditCriterias.CreateChildPermission(AppPermissions.Pages_Administration_LTAuditCriterias_Delete, L("DeleteLTAuditCriteria"));



            var ltAuditTypes = administration.CreateChildPermission(AppPermissions.Pages_Administration_LTAuditTypes, L("LTAuditTypes"));
            ltAuditTypes.CreateChildPermission(AppPermissions.Pages_Administration_LTAuditTypes_Create, L("CreateNewLTAuditType"));
            ltAuditTypes.CreateChildPermission(AppPermissions.Pages_Administration_LTAuditTypes_Edit, L("EditLTAuditType"));
            ltAuditTypes.CreateChildPermission(AppPermissions.Pages_Administration_LTAuditTypes_Delete, L("DeleteLTAuditType"));



            var ltDesignations = administration.CreateChildPermission(AppPermissions.Pages_Administration_LTDesignations, L("LTDesignations"));
            ltDesignations.CreateChildPermission(AppPermissions.Pages_Administration_LTDesignations_Create, L("CreateNewLTDesignation"));
            ltDesignations.CreateChildPermission(AppPermissions.Pages_Administration_LTDesignations_Edit, L("EditLTDesignation"));
            ltDesignations.CreateChildPermission(AppPermissions.Pages_Administration_LTDesignations_Delete, L("DeleteLTDesignation"));



            var tbltests = administration.CreateChildPermission(AppPermissions.Pages_Administration_Tbltests, L("Tbltests"));
            tbltests.CreateChildPermission(AppPermissions.Pages_Administration_Tbltests_Create, L("CreateNewTbltest"));
            tbltests.CreateChildPermission(AppPermissions.Pages_Administration_Tbltests_Edit, L("EditTbltest"));
            tbltests.CreateChildPermission(AppPermissions.Pages_Administration_Tbltests_Delete, L("DeleteTbltest"));



            


            var roles = administration.CreateChildPermission(AppPermissions.Pages_Administration_Roles, L("Roles"));
            roles.CreateChildPermission(AppPermissions.Pages_Administration_Roles_Create, L("CreatingNewRole"));
            roles.CreateChildPermission(AppPermissions.Pages_Administration_Roles_Edit, L("EditingRole"));
            roles.CreateChildPermission(AppPermissions.Pages_Administration_Roles_Delete, L("DeletingRole"));

            var users = administration.CreateChildPermission(AppPermissions.Pages_Administration_Users, L("Users"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Create, L("CreatingNewUser"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Edit, L("EditingUser"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Delete, L("DeletingUser"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_ChangePermissions, L("ChangingPermissions"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Impersonation, L("LoginForUsers"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Unlock, L("Unlock"));

            var languages = administration.CreateChildPermission(AppPermissions.Pages_Administration_Languages, L("Languages"));
            languages.CreateChildPermission(AppPermissions.Pages_Administration_Languages_Create, L("CreatingNewLanguage"), multiTenancySides: _isMultiTenancyEnabled ? MultiTenancySides.Host : MultiTenancySides.Tenant);
            languages.CreateChildPermission(AppPermissions.Pages_Administration_Languages_Edit, L("EditingLanguage"), multiTenancySides: _isMultiTenancyEnabled ? MultiTenancySides.Host : MultiTenancySides.Tenant);
            languages.CreateChildPermission(AppPermissions.Pages_Administration_Languages_Delete, L("DeletingLanguages"), multiTenancySides: _isMultiTenancyEnabled ? MultiTenancySides.Host : MultiTenancySides.Tenant);
            languages.CreateChildPermission(AppPermissions.Pages_Administration_Languages_ChangeTexts, L("ChangingTexts"));

            administration.CreateChildPermission(AppPermissions.Pages_Administration_AuditLogs, L("AuditLogs"));

            var organizationUnits = administration.CreateChildPermission(AppPermissions.Pages_Administration_OrganizationUnits, L("OrganizationUnits"));
            organizationUnits.CreateChildPermission(AppPermissions.Pages_Administration_OrganizationUnits_ManageOrganizationTree, L("ManagingOrganizationTree"));
            organizationUnits.CreateChildPermission(AppPermissions.Pages_Administration_OrganizationUnits_ManageMembers, L("ManagingMembers"));
            organizationUnits.CreateChildPermission(AppPermissions.Pages_Administration_OrganizationUnits_ManageRoles, L("ManagingRoles"));

            administration.CreateChildPermission(AppPermissions.Pages_Administration_UiCustomization, L("VisualSettings"));

            var webhooks = administration.CreateChildPermission(AppPermissions.Pages_Administration_WebhookSubscription, L("Webhooks"));
            webhooks.CreateChildPermission(AppPermissions.Pages_Administration_WebhookSubscription_Create, L("CreatingWebhooks"));
            webhooks.CreateChildPermission(AppPermissions.Pages_Administration_WebhookSubscription_Edit, L("EditingWebhooks"));
            webhooks.CreateChildPermission(AppPermissions.Pages_Administration_WebhookSubscription_ChangeActivity, L("ChangingWebhookActivity"));
            webhooks.CreateChildPermission(AppPermissions.Pages_Administration_WebhookSubscription_Detail, L("DetailingSubscription"));
            webhooks.CreateChildPermission(AppPermissions.Pages_Administration_Webhook_ListSendAttempts, L("ListingSendAttempts"));
            webhooks.CreateChildPermission(AppPermissions.Pages_Administration_Webhook_ResendWebhook, L("ResendingWebhook"));

            var dynamicParameters = administration.CreateChildPermission(AppPermissions.Pages_Administration_DynamicParameters, L("DynamicParameters"));
            dynamicParameters.CreateChildPermission(AppPermissions.Pages_Administration_DynamicParameters_Create, L("CreatingDynamicParameters"));
            dynamicParameters.CreateChildPermission(AppPermissions.Pages_Administration_DynamicParameters_Edit, L("EditingDynamicParameters"));
            dynamicParameters.CreateChildPermission(AppPermissions.Pages_Administration_DynamicParameters_Delete, L("DeletingDynamicParameters"));

            var dynamicParameterValues = dynamicParameters.CreateChildPermission(AppPermissions.Pages_Administration_DynamicParameterValue, L("DynamicParameterValue"));
            dynamicParameterValues.CreateChildPermission(AppPermissions.Pages_Administration_DynamicParameterValue_Create, L("CreatingDynamicParameterValue"));
            dynamicParameterValues.CreateChildPermission(AppPermissions.Pages_Administration_DynamicParameterValue_Edit, L("EditingDynamicParameterValue"));
            dynamicParameterValues.CreateChildPermission(AppPermissions.Pages_Administration_DynamicParameterValue_Delete, L("DeletingDynamicParameterValue"));

            var entityDynamicParameters = dynamicParameters.CreateChildPermission(AppPermissions.Pages_Administration_EntityDynamicParameters, L("EntityDynamicParameters"));
            entityDynamicParameters.CreateChildPermission(AppPermissions.Pages_Administration_EntityDynamicParameters_Create, L("CreatingEntityDynamicParameters"));
            entityDynamicParameters.CreateChildPermission(AppPermissions.Pages_Administration_EntityDynamicParameters_Edit, L("EditingEntityDynamicParameters"));
            entityDynamicParameters.CreateChildPermission(AppPermissions.Pages_Administration_EntityDynamicParameters_Delete, L("DeletingEntityDynamicParameters"));

            var entityDynamicParameterValues = dynamicParameters.CreateChildPermission(AppPermissions.Pages_Administration_EntityDynamicParameterValue, L("EntityDynamicParameterValue"));
            entityDynamicParameterValues.CreateChildPermission(AppPermissions.Pages_Administration_EntityDynamicParameterValue_Create, L("CreatingEntityDynamicParameterValue"));
            entityDynamicParameterValues.CreateChildPermission(AppPermissions.Pages_Administration_EntityDynamicParameterValue_Edit, L("EditingEntityDynamicParameterValue"));
            entityDynamicParameterValues.CreateChildPermission(AppPermissions.Pages_Administration_EntityDynamicParameterValue_Delete, L("DeletingEntityDynamicParameterValue"));

            //TENANT-SPECIFIC PERMISSIONS

            pages.CreateChildPermission(AppPermissions.Pages_Tenant_Dashboard, L("Dashboard"), multiTenancySides: MultiTenancySides.Tenant);

            administration.CreateChildPermission(AppPermissions.Pages_Administration_Tenant_Settings, L("Settings"), multiTenancySides: MultiTenancySides.Tenant);
            administration.CreateChildPermission(AppPermissions.Pages_Administration_Tenant_SubscriptionManagement, L("Subscription"), multiTenancySides: MultiTenancySides.Tenant);

            //HOST-SPECIFIC PERMISSIONS

            var editions = pages.CreateChildPermission(AppPermissions.Pages_Editions, L("Editions"), multiTenancySides: MultiTenancySides.Host);
            editions.CreateChildPermission(AppPermissions.Pages_Editions_Create, L("CreatingNewEdition"), multiTenancySides: MultiTenancySides.Host);
            editions.CreateChildPermission(AppPermissions.Pages_Editions_Edit, L("EditingEdition"), multiTenancySides: MultiTenancySides.Host);
            editions.CreateChildPermission(AppPermissions.Pages_Editions_Delete, L("DeletingEdition"), multiTenancySides: MultiTenancySides.Host);
            editions.CreateChildPermission(AppPermissions.Pages_Editions_MoveTenantsToAnotherEdition, L("MoveTenantsToAnotherEdition"), multiTenancySides: MultiTenancySides.Host);

            var tenants = pages.CreateChildPermission(AppPermissions.Pages_Tenants, L("Tenants"), multiTenancySides: MultiTenancySides.Host);
            tenants.CreateChildPermission(AppPermissions.Pages_Tenants_Create, L("CreatingNewTenant"), multiTenancySides: MultiTenancySides.Host);
            tenants.CreateChildPermission(AppPermissions.Pages_Tenants_Edit, L("EditingTenant"), multiTenancySides: MultiTenancySides.Host);
            tenants.CreateChildPermission(AppPermissions.Pages_Tenants_ChangeFeatures, L("ChangingFeatures"), multiTenancySides: MultiTenancySides.Host);
            tenants.CreateChildPermission(AppPermissions.Pages_Tenants_Delete, L("DeletingTenant"), multiTenancySides: MultiTenancySides.Host);
            tenants.CreateChildPermission(AppPermissions.Pages_Tenants_Impersonation, L("LoginForTenants"), multiTenancySides: MultiTenancySides.Host);

            administration.CreateChildPermission(AppPermissions.Pages_Administration_Host_Settings, L("Settings"), multiTenancySides: MultiTenancySides.Host);
            administration.CreateChildPermission(AppPermissions.Pages_Administration_Host_Maintenance, L("Maintenance"), multiTenancySides: _isMultiTenancyEnabled ? MultiTenancySides.Host : MultiTenancySides.Tenant);
            administration.CreateChildPermission(AppPermissions.Pages_Administration_HangfireDashboard, L("HangfireDashboard"), multiTenancySides: _isMultiTenancyEnabled ? MultiTenancySides.Host : MultiTenancySides.Tenant);
            administration.CreateChildPermission(AppPermissions.Pages_Administration_Host_Dashboard, L("Dashboard"), multiTenancySides: MultiTenancySides.Host);
        }

        private static ILocalizableString L(string name)
        {
            return new LocalizableString(name, GRCConsts.LocalizationSourceName);
        }
    }
}
