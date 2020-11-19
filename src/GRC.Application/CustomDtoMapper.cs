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
