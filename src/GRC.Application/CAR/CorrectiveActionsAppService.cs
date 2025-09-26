using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Authorization.Users;
using Abp.BackgroundJobs;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Extensions;
using Abp.Linq;
using Abp.Linq.Extensions;
using Abp.Localization;
using Abp.Net.Mail;
using Abp.Notifications;
using Abp.Organizations;
using Abp.Timing;
using DocumentFormat.OpenXml.Spreadsheet;
using GRC.Authorization;
using GRC.Authorization.Roles;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Authorization.Users.Importing;
using GRC.CAR;
using GRC.CAR.CorrectiveActionNotification;
using GRC.CAR.Dtos;
using GRC.CAR.Exporting;
using GRC.DocumentControl;
using GRC.Dto;
using GRC.EntityFrameworkCore.StoreProcedure;
using GRC.FileStorage;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using GRC.InternalAudit;
using GRC.MOC;
using GRC.MRM.Dtos;
using GRC.MultiTenancy;
using GRC.Notifications;
using GRC.StoreProcedure;
using GRC.WorkManagement;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.WindowsAzure.Storage.Blob;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Net.Mail;
using System.Threading.Tasks;
using Twilio.TwiML.Fax;
using static Abp.Zero.Configuration.AbpZeroSettingNames;

namespace GRC.CAR
{
	[AbpAuthorize(AppPermissions.Pages_CorrectiveActions)]
    public class CorrectiveActionsAppService : GRCAppServiceBase, ICorrectiveActionsAppService
    {
		 private readonly IRepository<CorrectiveAction> _correctiveActionRepository;
        private readonly IRepository<AuditFinding> _auditFindingRepository;

        private readonly ICorrectiveActionsExcelExporter _correctiveActionsExcelExporter;
		 private readonly IRepository<NCSource,int> _lookup_ncSourceRepository;
		 private readonly IRepository<InternalAuditSchedule,int> _lookup_internalAuditScheduleRepository;
		 private readonly IRepository<OrganizationUnit,long> _lookup_organizationUnitRepository;
		 private readonly IRepository<GRC.DocumentControl.DocumentManagement,int> _lookup_documentManagementRepository;
		 private readonly IRepository<User,long> _lookup_userRepository;
        private readonly IRepository<UserRole, long> _userRoleRepository;
        private readonly IRepository<Role> _roleRepository;
        private readonly IStoreProcedureRepository _storeProcedureRepository;
        private readonly IEmailSender _emailSender;
        private readonly IRepository<InternalAuditPlan> _internalAuditPlanRepository;
        private readonly IUserEmailer _userEmailer;
        private readonly IAppNotifier _appNotifier;
        private readonly IRepository<UserOrganizationUnit, long> _userOrganizationUnitRepository;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IRepository<Project> _projectRepository;
        private readonly IBlobMethods _blobMethods;
        private readonly IHttpContextAccessor _httpContextAccessor;
        protected readonly IBackgroundJobManager BackgroundJobManager;
        public IAsyncQueryableExecuter AsyncQueryableExecuter
        {
            get;
            set;
        }

        public CorrectiveActionsAppService(IHttpContextAccessor httpContextAccessor,IBlobMethods blobMethods,IRepository<Project> projectRepository,IUnitOfWorkManager unitOfWorkManager, IEmailSender emailSender,IStoreProcedureRepository storeProcedureRepository,IRepository<UserOrganizationUnit, long> userOrganizationUnitRepository,IRepository<AuditFinding> auditFindingRepository,IAppNotifier appNotifier,IUserEmailer userEmailer,IRepository<Role> roleRepository,IRepository<UserRole, long> userRoleRepository,IRepository<CorrectiveAction> correctiveActionRepository, ICorrectiveActionsExcelExporter correctiveActionsExcelExporter , IRepository<NCSource, int> lookup_ncSourceRepository, IRepository<InternalAuditSchedule, int> lookup_internalAuditScheduleRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<GRC.DocumentControl.DocumentManagement, int> lookup_documentManagementRepository, IRepository<User, long> lookup_userRepository, IBackgroundJobManager backgroundJobManager, IRepository<InternalAuditPlan> internalAuditPlanRepository) 
		  {
            _httpContextAccessor = httpContextAccessor;
            _blobMethods = blobMethods;
            _projectRepository = projectRepository;
            _auditFindingRepository = auditFindingRepository;
            _correctiveActionRepository = correctiveActionRepository;
			_correctiveActionsExcelExporter = correctiveActionsExcelExporter;
			_lookup_ncSourceRepository = lookup_ncSourceRepository;
		_lookup_internalAuditScheduleRepository = lookup_internalAuditScheduleRepository;
		_lookup_organizationUnitRepository = lookup_organizationUnitRepository;
		_lookup_documentManagementRepository = lookup_documentManagementRepository;
		_lookup_userRepository = lookup_userRepository;
            _userRoleRepository = userRoleRepository;
            _userEmailer = userEmailer;
            _emailSender = emailSender;
            _appNotifier =appNotifier;
            _roleRepository = roleRepository;
            _userOrganizationUnitRepository = userOrganizationUnitRepository;
            _storeProcedureRepository = storeProcedureRepository;
            _unitOfWorkManager = unitOfWorkManager;
            BackgroundJobManager = backgroundJobManager;
            _internalAuditPlanRepository = internalAuditPlanRepository;
        }

        public async Task<PagedResultDto<GetCorrectiveActionForViewDto>> GetAll(GetAllCorrectiveActionsInput input)
         {
            if (await UserManager.IsInRoleAsync(await UserManager.FindByIdAsync(AbpSession.UserId.ToString()), "Admin"))
            {
                var filteredCorrectiveActions = _correctiveActionRepository.GetAll()
                            .Include(e => e.InternalAuditScheduleFk)
                            .Include(e => e.ProductionOrganizationUnitFk)
                            .Include(e => e.DocumentManagementFk)
                            .Include(e => e.EquipmentOrganizationUnitFk)
                            .Include(e => e.HRUserFk)
                            .Include(e => e.NCOrganizationUnitFk)
                            .Include(e => e.ReassignUserFk)
                            .Include(e => e.CorrectionAssignedToFk)
                            .Include(e => e.CorrectionVerificationUserFk)
                            .Include(e => e.InvestigationUserFk)
                            .Include(e => e.ReviewAndApproveUserFk)
                            .Include(e => e.CorrectiveUserFk)
                            .Include(e => e.ReviewAndVerificationUserFk)
                            .Include(e => e.CorrectionActionTakekByFk)
                            .Include(e => e.ReviewAndVerficationUserFk)
                            .Include(e => e.ReviewAndApprovedByFk)
                            .Include(e => e.CorrectiveActionByFk)
                            .Include(e => e.SentbackUserFk)
                            .Include(e => e.ActionVerfiedUserFk)
                            .Include(e => e.OrganizationUnitFk)
                            .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.CustomerName.Contains(input.Filter) || e.CustomerRepresentative.Contains(input.Filter) || e.CustomerContact.Contains(input.Filter) || e.CustomerEmail.Contains(input.Filter) || e.ProcessDescription.Contains(input.Filter) || e.ProcessLocation.Contains(input.Filter) || e.ProductDescription.Contains(input.Filter) || e.BatchNo.Contains(input.Filter) || e.DesignDescription.Contains(input.Filter) || e.DesignFileNo.Contains(input.Filter) || e.CurrentVersion.Contains(input.Filter) || e.ServiceDescription.Contains(input.Filter) || e.ServiceLocation.Contains(input.Filter) || e.ServiceCustomer.Contains(input.Filter) || e.FieldStaff.Contains(input.Filter) || e.LegalIssue.Contains(input.Filter) || e.ExternalAuthority.Contains(input.Filter) || e.Jurisdiction.Contains(input.Filter) || e.CaseId.Contains(input.Filter) || e.SupplierName.Contains(input.Filter) || e.SupplierContact.Contains(input.Filter) || e.SupplierLocation.Contains(input.Filter) || e.POId.Contains(input.Filter) || e.EquipmentName.Contains(input.Filter) || e.EquipmentId.Contains(input.Filter) || e.EquipmentLocation.Contains(input.Filter) || e.SupplierEmail.Contains(input.Filter) || e.NCSubject.Contains(input.Filter) || e.NCDescription.Contains(input.Filter) || e.NCSignature.Contains(input.Filter) || e.IsAcceptedReason.Contains(input.Filter) || e.MRSignature.Contains(input.Filter) || e.CorrectionDescription.Contains(input.Filter) || e.CorrectionSingature.Contains(input.Filter) || e.ReviewAndVerficationDescription.Contains(input.Filter) || e.ReviewAndVerficationSignature.Contains(input.Filter) || e.InvestigationDescription.Contains(input.Filter) || e.ConclusionReason.Contains(input.Filter) || e.CorrectiveDescription.Contains(input.Filter) || e.RCASignature.Contains(input.Filter) || e.ReviewAndApprovedSignature.Contains(input.Filter) || e.CorrectiveActionComments.Contains(input.Filter) || e.CorrectiveActionSignature.Contains(input.Filter) || e.ActionSignature.Contains(input.Filter));
                //.WhereIf(input.MinNCCategoryIdFilter != null, e => e.NCCategoryId >= input.MinNCCategoryIdFilter)
                //.WhereIf(input.MaxNCCategoryIdFilter != null, e => e.NCCategoryId <= input.MaxNCCategoryIdFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.CustomerNameFilter),  e => e.CustomerName == input.CustomerNameFilter)
                //.WhereIf(input.MinCustomerIdFilter != null, e => e.CustomerId >= input.MinCustomerIdFilter)
                //.WhereIf(input.MaxCustomerIdFilter != null, e => e.CustomerId <= input.MaxCustomerIdFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.CustomerRepresentativeFilter),  e => e.CustomerRepresentative == input.CustomerRepresentativeFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.CustomerContactFilter),  e => e.CustomerContact == input.CustomerContactFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.CustomerEmailFilter),  e => e.CustomerEmail == input.CustomerEmailFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.ProcessDescriptionFilter),  e => e.ProcessDescription == input.ProcessDescriptionFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.ProcessLocationFilter),  e => e.ProcessLocation == input.ProcessLocationFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.ProductDescriptionFilter),  e => e.ProductDescription == input.ProductDescriptionFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.BatchNoFilter),  e => e.BatchNo == input.BatchNoFilter)
                //.WhereIf(input.MinProductionDateFilter != null, e => e.ProductionDate >= input.MinProductionDateFilter)
                //.WhereIf(input.MaxProductionDateFilter != null, e => e.ProductionDate <= input.MaxProductionDateFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.DesignDescriptionFilter),  e => e.DesignDescription == input.DesignDescriptionFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.DesignFileNoFilter),  e => e.DesignFileNo == input.DesignFileNoFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.CurrentVersionFilter),  e => e.CurrentVersion == input.CurrentVersionFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.ServiceDescriptionFilter),  e => e.ServiceDescription == input.ServiceDescriptionFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.ServiceLocationFilter),  e => e.ServiceLocation == input.ServiceLocationFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.ServiceCustomerFilter),  e => e.ServiceCustomer == input.ServiceCustomerFilter)
                //.WhereIf(input.MinDateOfServiceFilter != null, e => e.DateOfService >= input.MinDateOfServiceFilter)
                //.WhereIf(input.MaxDateOfServiceFilter != null, e => e.DateOfService <= input.MaxDateOfServiceFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.FieldStaffFilter),  e => e.FieldStaff == input.FieldStaffFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.LegalIssueFilter),  e => e.LegalIssue == input.LegalIssueFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.ExternalAuthorityFilter),  e => e.ExternalAuthority == input.ExternalAuthorityFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.JurisdictionFilter),  e => e.Jurisdiction == input.JurisdictionFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.CaseIdFilter),  e => e.CaseId == input.CaseIdFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.SupplierNameFilter),  e => e.SupplierName == input.SupplierNameFilter)
                //.WhereIf(input.MinSupplierIdFilter != null, e => e.SupplierId >= input.MinSupplierIdFilter)
                //.WhereIf(input.MaxSupplierIdFilter != null, e => e.SupplierId <= input.MaxSupplierIdFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.SupplierContactFilter),  e => e.SupplierContact == input.SupplierContactFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.SupplierLocationFilter),  e => e.SupplierLocation == input.SupplierLocationFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.POIdFilter),  e => e.POId == input.POIdFilter)
                //.WhereIf(input.MinDateofProductFilter != null, e => e.DateofProduct >= input.MinDateofProductFilter)
                //.WhereIf(input.MaxDateofProductFilter != null, e => e.DateofProduct <= input.MaxDateofProductFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.EquipmentNameFilter),  e => e.EquipmentName == input.EquipmentNameFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.EquipmentIdFilter),  e => e.EquipmentId == input.EquipmentIdFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.EquipmentLocationFilter),  e => e.EquipmentLocation == input.EquipmentLocationFilter)
                //.WhereIf(input.MinEquipmentIssueTypeFilter != null, e => e.EquipmentIssueType >= input.MinEquipmentIssueTypeFilter)
                //.WhereIf(input.MaxEquipmentIssueTypeFilter != null, e => e.EquipmentIssueType <= input.MaxEquipmentIssueTypeFilter)
                //.WhereIf(input.MinHSEIssueTypeFilter != null, e => e.HSEIssueType >= input.MinHSEIssueTypeFilter)
                //.WhereIf(input.MaxHSEIssueTypeFilter != null, e => e.HSEIssueType <= input.MaxHSEIssueTypeFilter)
                //.WhereIf(input.MinHSEIssueSubTypeFilter != null, e => e.HSEIssueSubType >= input.MinHSEIssueSubTypeFilter)
                //.WhereIf(input.MaxHSEIssueSubTypeFilter != null, e => e.HSEIssueSubType <= input.MaxHSEIssueSubTypeFilter)
                //.WhereIf(input.MinEquipmentTypeFilter != null, e => e.EquipmentType >= input.MinEquipmentTypeFilter)
                //.WhereIf(input.MaxEquipmentTypeFilter != null, e => e.EquipmentType <= input.MaxEquipmentTypeFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.SupplierEmailFilter),  e => e.SupplierEmail == input.SupplierEmailFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.NCSubjectFilter),  e => e.NCSubject == input.NCSubjectFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.NCDescriptionFilter),  e => e.NCDescription == input.NCDescriptionFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.NCSignatureFilter),  e => e.NCSignature == input.NCSignatureFilter)
                //.WhereIf(input.IsAcceptedFilter > -1,  e => (input.IsAcceptedFilter == 1 && e.IsAccepted) || (input.IsAcceptedFilter == 0 && !e.IsAccepted) )
                //.WhereIf(!string.IsNullOrWhiteSpace(input.IsAcceptedReasonFilter),  e => e.IsAcceptedReason == input.IsAcceptedReasonFilter)
                //.WhereIf(input.IsReassignFilter > -1,  e => (input.IsReassignFilter == 1 && e.IsReassign) || (input.IsReassignFilter == 0 && !e.IsReassign) )
                //.WhereIf(!string.IsNullOrWhiteSpace(input.MRSignatureFilter),  e => e.MRSignature == input.MRSignatureFilter)
                //.WhereIf(input.MinCorrectionDueDateFilter != null, e => e.CorrectionDueDate >= input.MinCorrectionDueDateFilter)
                //.WhereIf(input.MaxCorrectionDueDateFilter != null, e => e.CorrectionDueDate <= input.MaxCorrectionDueDateFilter)
                //.WhereIf(input.MinCorrectionStatusFilter != null, e => e.CorrectionStatus >= input.MinCorrectionStatusFilter)
                //.WhereIf(input.MaxCorrectionStatusFilter != null, e => e.CorrectionStatus <= input.MaxCorrectionStatusFilter)
                //.WhereIf(input.MinCorrectionVerificationDueDateFilter != null, e => e.CorrectionVerificationDueDate >= input.MinCorrectionVerificationDueDateFilter)
                //.WhereIf(input.MaxCorrectionVerificationDueDateFilter != null, e => e.CorrectionVerificationDueDate <= input.MaxCorrectionVerificationDueDateFilter)
                //.WhereIf(input.MinCorrectionVerificationStatusFilter != null, e => e.CorrectionVerificationStatus >= input.MinCorrectionVerificationStatusFilter)
                //.WhereIf(input.MaxCorrectionVerificationStatusFilter != null, e => e.CorrectionVerificationStatus <= input.MaxCorrectionVerificationStatusFilter)
                //.WhereIf(input.MinInvestigationDueDateFilter != null, e => e.InvestigationDueDate >= input.MinInvestigationDueDateFilter)
                //.WhereIf(input.MaxInvestigationDueDateFilter != null, e => e.InvestigationDueDate <= input.MaxInvestigationDueDateFilter)
                //.WhereIf(input.MinInvestigationStatusFilter != null, e => e.InvestigationStatus >= input.MinInvestigationStatusFilter)
                //.WhereIf(input.MaxInvestigationStatusFilter != null, e => e.InvestigationStatus <= input.MaxInvestigationStatusFilter)
                //.WhereIf(input.MinReviewAndApproveDateFilter != null, e => e.ReviewAndApproveDate >= input.MinReviewAndApproveDateFilter)
                //.WhereIf(input.MaxReviewAndApproveDateFilter != null, e => e.ReviewAndApproveDate <= input.MaxReviewAndApproveDateFilter)
                //.WhereIf(input.MinReviewAndApproveStatusFilter != null, e => e.ReviewAndApproveStatus >= input.MinReviewAndApproveStatusFilter)
                //.WhereIf(input.MaxReviewAndApproveStatusFilter != null, e => e.ReviewAndApproveStatus <= input.MaxReviewAndApproveStatusFilter)
                //.WhereIf(input.MinCorrectiveDateFilter != null, e => e.CorrectiveDate >= input.MinCorrectiveDateFilter)
                //.WhereIf(input.MaxCorrectiveDateFilter != null, e => e.CorrectiveDate <= input.MaxCorrectiveDateFilter)
                //.WhereIf(input.MinCorrectiveStatusFilter != null, e => e.CorrectiveStatus >= input.MinCorrectiveStatusFilter)
                //.WhereIf(input.MaxCorrectiveStatusFilter != null, e => e.CorrectiveStatus <= input.MaxCorrectiveStatusFilter)
                //.WhereIf(input.MinReviewAndVerificationDateFilter != null, e => e.ReviewAndVerificationDate >= input.MinReviewAndVerificationDateFilter)
                //.WhereIf(input.MaxReviewAndVerificationDateFilter != null, e => e.ReviewAndVerificationDate <= input.MaxReviewAndVerificationDateFilter)
                //.WhereIf(input.MinReviewAndVerificationStatusFilter != null, e => e.ReviewAndVerificationStatus >= input.MinReviewAndVerificationStatusFilter)
                //.WhereIf(input.MaxReviewAndVerificationStatusFilter != null, e => e.ReviewAndVerificationStatus <= input.MaxReviewAndVerificationStatusFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectionDescriptionFilter),  e => e.CorrectionDescription == input.CorrectionDescriptionFilter)
                //.WhereIf(input.MinCorrectionImplementationDateFilter != null, e => e.CorrectionImplementationDate >= input.MinCorrectionImplementationDateFilter)
                //.WhereIf(input.MaxCorrectionImplementationDateFilter != null, e => e.CorrectionImplementationDate <= input.MaxCorrectionImplementationDateFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectionSingatureFilter),  e => e.CorrectionSingature == input.CorrectionSingatureFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.ReviewAndVerficationDescriptionFilter),  e => e.ReviewAndVerficationDescription == input.ReviewAndVerficationDescriptionFilter)
                //.WhereIf(input.MinReviewAndVerficationDateFilter != null, e => e.ReviewAndVerficationDate >= input.MinReviewAndVerficationDateFilter)
                //.WhereIf(input.MaxReviewAndVerficationDateFilter != null, e => e.ReviewAndVerficationDate <= input.MaxReviewAndVerficationDateFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.ReviewAndVerficationSignatureFilter),  e => e.ReviewAndVerficationSignature == input.ReviewAndVerficationSignatureFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.InvestigationDescriptionFilter),  e => e.InvestigationDescription == input.InvestigationDescriptionFilter)
                //.WhereIf(input.MinRCAMethodFilter != null, e => e.RCAMethod >= input.MinRCAMethodFilter)
                //.WhereIf(input.MaxRCAMethodFilter != null, e => e.RCAMethod <= input.MaxRCAMethodFilter)
                //.WhereIf(input.IsConclusionFilter > -1,  e => (input.IsConclusionFilter == 1 && e.IsConclusion) || (input.IsConclusionFilter == 0 && !e.IsConclusion) )
                //.WhereIf(!string.IsNullOrWhiteSpace(input.ConclusionReasonFilter),  e => e.ConclusionReason == input.ConclusionReasonFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectiveDescriptionFilter),  e => e.CorrectiveDescription == input.CorrectiveDescriptionFilter)
                //.WhereIf(input.IsProposedRequiredFilter > -1,  e => (input.IsProposedRequiredFilter == 1 && e.IsProposedRequired) || (input.IsProposedRequiredFilter == 0 && !e.IsProposedRequired) )
                //.WhereIf(input.MinStaffSelectionFilter != null, e => e.StaffSelection >= input.MinStaffSelectionFilter)
                //.WhereIf(input.MaxStaffSelectionFilter != null, e => e.StaffSelection <= input.MaxStaffSelectionFilter)
                //.WhereIf(input.MinRCADateFilter != null, e => e.RCADate >= input.MinRCADateFilter)
                //.WhereIf(input.MaxRCADateFilter != null, e => e.RCADate <= input.MaxRCADateFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.RCASignatureFilter),  e => e.RCASignature == input.RCASignatureFilter)
                //.WhereIf(input.IsReviewAndApprovedFilter > -1,  e => (input.IsReviewAndApprovedFilter == 1 && e.IsReviewAndApproved) || (input.IsReviewAndApprovedFilter == 0 && !e.IsReviewAndApproved) )
                //.WhereIf(!string.IsNullOrWhiteSpace(input.ReviewAndApprovedSignatureFilter),  e => e.ReviewAndApprovedSignature == input.ReviewAndApprovedSignatureFilter)
                //.WhereIf(input.MinCorrectiveActionIdFilter != null, e => e.CorrectiveActionId >= input.MinCorrectiveActionIdFilter)
                //.WhereIf(input.MaxCorrectiveActionIdFilter != null, e => e.CorrectiveActionId <= input.MaxCorrectiveActionIdFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectiveActionCommentsFilter),  e => e.CorrectiveActionComments == input.CorrectiveActionCommentsFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectiveActionSignatureFilter),  e => e.CorrectiveActionSignature == input.CorrectiveActionSignatureFilter)
                //.WhereIf(input.MinCorrectiveActionDateFilter != null, e => e.CorrectiveActionDate >= input.MinCorrectiveActionDateFilter)
                //.WhereIf(input.MaxCorrectiveActionDateFilter != null, e => e.CorrectiveActionDate <= input.MaxCorrectiveActionDateFilter)
                //.WhereIf(input.IsRequiredFilter > -1,  e => (input.IsRequiredFilter == 1 && e.IsRequired) || (input.IsRequiredFilter == 0 && !e.IsRequired) )
                //.WhereIf(input.IsConcernedFilter > -1,  e => (input.IsConcernedFilter == 1 && e.IsConcerned) || (input.IsConcernedFilter == 0 && !e.IsConcerned) )
                //.WhereIf(input.IsNotifiedFilter > -1,  e => (input.IsNotifiedFilter == 1 && e.IsNotified) || (input.IsNotifiedFilter == 0 && !e.IsNotified) )
                //.WhereIf(input.IsEffectiveFilter > -1,  e => (input.IsEffectiveFilter == 1 && e.IsEffective) || (input.IsEffectiveFilter == 0 && !e.IsEffective) )
                //.WhereIf(!string.IsNullOrWhiteSpace(input.ActionSignatureFilter),  e => e.ActionSignature == input.ActionSignatureFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.NCSourceNameFilter), e => e.NCSourceFk != null && e.NCSourceFk.Name == input.NCSourceNameFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.InternalAuditScheduleAuditPurposeFilter), e => e.InternalAuditScheduleFk != null && e.InternalAuditScheduleFk.AuditPurpose == input.InternalAuditScheduleAuditPurposeFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.ProductionOrganizationUnitFk != null && e.ProductionOrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.DocumentManagementDocumentNameFilter), e => e.DocumentManagementFk != null && e.DocumentManagementFk.DocumentName == input.DocumentManagementDocumentNameFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayName2Filter), e => e.EquipmentOrganizationUnitFk != null && e.EquipmentOrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayName2Filter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.HRUserFk != null && e.HRUserFk.Name == input.UserNameFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayName3Filter), e => e.NCOrganizationUnitFk != null && e.NCOrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayName3Filter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.ReassignUserFk != null && e.ReassignUserFk.Name == input.UserName2Filter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName3Filter), e => e.CorrectionAssignedToFk != null && e.CorrectionAssignedToFk.Name == input.UserName3Filter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName4Filter), e => e.CorrectionVerificationUserFk != null && e.CorrectionVerificationUserFk.Name == input.UserName4Filter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName5Filter), e => e.InvestigationUserFk != null && e.InvestigationUserFk.Name == input.UserName5Filter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName6Filter), e => e.ReviewAndApproveUserFk != null && e.ReviewAndApproveUserFk.Name == input.UserName6Filter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName7Filter), e => e.CorrectiveUserFk != null && e.CorrectiveUserFk.Name == input.UserName7Filter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName8Filter), e => e.ReviewAndVerificationUserFk != null && e.ReviewAndVerificationUserFk.Name == input.UserName8Filter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName9Filter), e => e.CorrectionActionTakekByFk != null && e.CorrectionActionTakekByFk.Name == input.UserName9Filter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName10Filter), e => e.ReviewAndVerficationUserFk != null && e.ReviewAndVerficationUserFk.Name == input.UserName10Filter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName11Filter), e => e.ReviewAndApprovedByFk != null && e.ReviewAndApprovedByFk.Name == input.UserName11Filter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName12Filter), e => e.CorrectiveActionByFk != null && e.CorrectiveActionByFk.Name == input.UserName12Filter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName13Filter), e => e.SentbackUserFk != null && e.SentbackUserFk.Name == input.UserName13Filter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName14Filter), e => e.ActionVerfiedUserFk != null && e.ActionVerfiedUserFk.Name == input.UserName14Filter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayName4Filter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayName4Filter);

                var pagedAndFilteredCorrectiveActions = filteredCorrectiveActions
                    .OrderBy(input.Sorting ?? "id desc")
                    .PageBy(input);

                var correctiveActions = from o in pagedAndFilteredCorrectiveActions
                                            //join o1 in _lookup_ncSourceRepository.GetAll() on o.NCSourceId equals o1.Id into j1
                                            //from s1 in j1.DefaultIfEmpty()

                                        //join o2 in _lookup_internalAuditScheduleRepository.GetAll() on o.InternalAuditScheduleId equals o2.Id into j2
                                        //from s2 in j2.DefaultIfEmpty()

                                        join o3 in _lookup_organizationUnitRepository.GetAll() on o.ProductionOrganizationUnitId equals o3.Id into j3
                                        from s3 in j3.DefaultIfEmpty()

                                        //join o4 in _lookup_documentManagementRepository.GetAll() on o.DocumentManagementId equals o4.Id into j4
                                        //from s4 in j4.DefaultIfEmpty()

                                        join o5 in _lookup_organizationUnitRepository.GetAll() on o.EquipmentOrganizationUnitId equals o5.Id into j5
                                        from s5 in j5.DefaultIfEmpty()

                                        join o6 in _lookup_userRepository.GetAll() on o.HRUserId equals o6.Id into j6
                                        from s6 in j6.DefaultIfEmpty()

                                        join o7 in _lookup_organizationUnitRepository.GetAll() on o.NCOrganizationUnitId equals o7.Id into j7
                                        from s7 in j7.DefaultIfEmpty()

                                            //join o8 in _lookup_userRepository.GetAll() on o.ReassignUserId equals o8.Id into j8
                                            //from s8 in j8.DefaultIfEmpty()

                                            //join o9 in _lookup_userRepository.GetAll() on o.CorrectionAssignedTo equals o9.Id into j9
                                            //from s9 in j9.DefaultIfEmpty()

                                            //join o10 in _lookup_userRepository.GetAll() on o.CorrectionVerificationUserID equals o10.Id into j10
                                            //from s10 in j10.DefaultIfEmpty()

                                            //join o11 in _lookup_userRepository.GetAll() on o.InvestigationUserId equals o11.Id into j11
                                            //from s11 in j11.DefaultIfEmpty()

                                            //join o12 in _lookup_userRepository.GetAll() on o.ReviewAndApproveUserId equals o12.Id into j12
                                            //from s12 in j12.DefaultIfEmpty()

                                            //join o13 in _lookup_userRepository.GetAll() on o.CorrectiveUserId equals o13.Id into j13
                                            //from s13 in j13.DefaultIfEmpty()

                                            //join o14 in _lookup_userRepository.GetAll() on o.ReviewAndVerificationUserId equals o14.Id into j14
                                            //from s14 in j14.DefaultIfEmpty()

                                            //join o15 in _lookup_userRepository.GetAll() on o.CorrectionActionTakekById equals o15.Id into j15
                                            //from s15 in j15.DefaultIfEmpty()

                                            //join o16 in _lookup_userRepository.GetAll() on o.ReviewAndVerficationUserId equals o16.Id into j16
                                            //from s16 in j16.DefaultIfEmpty()

                                            //join o17 in _lookup_userRepository.GetAll() on o.ReviewAndApprovedById equals o17.Id into j17
                                            //from s17 in j17.DefaultIfEmpty()

                                            //join o18 in _lookup_userRepository.GetAll() on o.CorrectiveActionById equals o18.Id into j18
                                            //from s18 in j18.DefaultIfEmpty()

                                            //join o19 in _lookup_userRepository.GetAll() on o.SentbackUserId equals o19.Id into j19
                                            //from s19 in j19.DefaultIfEmpty()

                                            //join o20 in _lookup_userRepository.GetAll() on o.ActionVerfiedUserId equals o20.Id into j20
                                            //from s20 in j20.DefaultIfEmpty()

                                            //join o21 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o21.Id into j21
                                            //from s21 in j21.DefaultIfEmpty()
                                        join o15 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o15.Id into j15
                                        from s15 in j15.DefaultIfEmpty()
                                        select new GetCorrectiveActionForViewDto()
                                        {
                                            CorrectiveAction = new CorrectiveActionDto
                                            {
                                                AutoCode = o.AutoCode,
                                                NCCategoryId = o.NCCategoryId,
                                                CustomerName = o.CustomerName,
                                                CustomerId = o.CustomerId,
                                                CustomerRepresentative = o.CustomerRepresentative,
                                                CustomerContact = o.CustomerContact,
                                                CustomerEmail = o.CustomerEmail,
                                                ProcessDescription = o.ProcessDescription,
                                                ProcessLocation = o.ProcessLocation,
                                                ProductDescription = o.ProductDescription,
                                                BatchNo = o.BatchNo,
                                                ProductionDate = o.ProductionDate,
                                                DesignDescription = o.DesignDescription,
                                                DesignFileNo = o.DesignFileNo,
                                                CurrentVersion = o.CurrentVersion,
                                                ServiceDescription = o.ServiceDescription,
                                                ServiceLocation = o.ServiceLocation,
                                                ServiceCustomer = o.ServiceCustomer,
                                                DateOfService = o.DateOfService,
                                                FieldStaff = o.FieldStaff,
                                                LegalIssue = o.LegalIssue,
                                                ExternalAuthority = o.ExternalAuthority,
                                                Jurisdiction = o.Jurisdiction,
                                                CaseId = o.CaseId,
                                                SupplierName = o.SupplierName,
                                                SupplierId = o.SupplierId,
                                                SupplierContact = o.SupplierContact,
                                                SupplierLocation = o.SupplierLocation,
                                                POId = o.POId,
                                                DateofProduct = o.DateofProduct,
                                                EquipmentName = o.EquipmentName,
                                                EquipmentId = o.EquipmentId,
                                                EquipmentLocation = o.EquipmentLocation,
                                                EquipmentIssueType = o.EquipmentIssueType,
                                                HSEIssueType = o.HSEIssueType,
                                                HSEIssueSubType = o.HSEIssueSubType,
                                                EquipmentType = o.EquipmentType,
                                                SupplierEmail = o.SupplierEmail,
                                                NCSubject = o.NCSubject,
                                                NCDescription = o.NCDescription,
                                                NCSignature = o.NCSignature,
                                                IsAccepted = o.IsAccepted,
                                                IsAcceptedReason = o.IsAcceptedReason,
                                                IsReassign = o.IsReassign,
                                                MRSignature = o.MRSignature,
                                                CorrectionDueDate = o.CorrectionDueDate,
                                                CorrectionStatus = o.CorrectionStatus,
                                                CorrectionVerificationDueDate = o.CorrectionVerificationDueDate,
                                                CorrectionVerificationStatus = o.CorrectionVerificationStatus,
                                                InvestigationDueDate = o.InvestigationDueDate,
                                                InvestigationStatus = o.InvestigationStatus,
                                                ReviewAndApproveDate = o.ReviewAndApproveDate,
                                                ReviewAndApproveStatus = o.ReviewAndApproveStatus,
                                                CorrectiveDate = o.CorrectiveDate,
                                                CorrectiveStatus = o.CorrectiveStatus,
                                                ReviewAndVerificationDate = o.ReviewAndVerificationDate,
                                                ReviewAndVerificationStatus = o.ReviewAndVerificationStatus,
                                                CorrectionDescription = o.CorrectionDescription,
                                                CorrectionImplementationDate = o.CorrectionImplementationDate,
                                                CorrectionSingature = o.CorrectionSingature,
                                                ReviewAndVerficationDescription = o.ReviewAndVerficationDescription,
                                                ReviewAndVerficationDate = o.ReviewAndVerficationDate,
                                                ReviewAndVerficationSignature = o.ReviewAndVerficationSignature,
                                                InvestigationDescription = o.InvestigationDescription,
                                                RCAMethod = o.RCAMethod,
                                                IsConclusion = o.IsConclusion,
                                                ConclusionReason = o.ConclusionReason,
                                                CorrectiveDescription = o.CorrectiveDescription,
                                                IsProposedRequired = o.IsProposedRequired,
                                                RCADate = o.RCADate,
                                                RCASignature = o.RCASignature,
                                                IsReviewAndApproved = o.IsReviewAndApproved,
                                                ReviewAndApprovedSignature = o.ReviewAndApprovedSignature,
                                                CorrectiveActionId = o.CorrectiveActionId,
                                                CorrectiveActionComments = o.CorrectiveActionComments,
                                                CorrectiveActionSignature = o.CorrectiveActionSignature,
                                                CorrectiveActionDate = o.CorrectiveActionDate,
                                                IsRequired = o.IsRequired,
                                                IsConcerned = o.IsConcerned,
                                                IsNotified = o.IsNotified,
                                                IsEffective = o.IsEffective,
                                                ActionSignature = o.ActionSignature,
                                                Id = o.Id,
                                                Status = o.Status,
                                                CreationTime = o.CreationTime,
                                            CreatorUserId = o.CreatorUserId

                                            },
                                        //    InternalAuditScheduleAuditPurpose = s2 == null || s2.AuditPurpose == null ? "" : s2.AuditPurpose.ToString(),
                                            OrganizationUnitDisplayName = s3 == null || s3.DisplayName == null ? "" : s3.DisplayName.ToString(),
                                       //     DocumentManagementDocumentName = s4 == null || s4.DocumentName == null ? "" : s4.DocumentName.ToString(),
                                            OrganizationUnitDisplayName2 = s5 == null || s5.DisplayName == null ? "" : s5.DisplayName.ToString(),
                                            UserName = s6 == null || s6.Name == null ? "" : s6.Name.ToString(),
                                            OrganizationUnitDisplayName3 = s7 == null || s7.DisplayName == null ? "" : s7.DisplayName.ToString(),
                                            //UserName2 = s8 == null || s8.Name == null ? "" : s8.Name.ToString(),
                                            //UserName3 = s9 == null || s9.Name == null ? "" : s9.Name.ToString(),
                                            //UserName4 = s10 == null || s10.Name == null ? "" : s10.Name.ToString(),
                                            //UserName5 = s11 == null || s11.Name == null ? "" : s11.Name.ToString(),
                                            //UserName6 = s12 == null || s12.Name == null ? "" : s12.Name.ToString(),
                                            //UserName7 = s13 == null || s13.Name == null ? "" : s13.Name.ToString(),
                                            //UserName8 = s14 == null || s14.Name == null ? "" : s14.Name.ToString(),
                                            UserName9 = s15 == null || s15.FullName == null ? "" : s15.FullName.ToString(),
                                            //UserName10 = s16 == null || s16.Name == null ? "" : s16.Name.ToString(),
                                            //UserName11 = s17 == null || s17.Name == null ? "" : s17.Name.ToString(),
                                            //UserName12 = s18 == null || s18.Name == null ? "" : s18.Name.ToString(),
                                            //UserName13 = s19 == null || s19.Name == null ? "" : s19.Name.ToString(),
                                            //UserName14 = s20 == null || s20.Name == null ? "" : s20.Name.ToString(),
                                            //OrganizationUnitDisplayName4 = s21 == null || s21.DisplayName == null ? "" : s21.DisplayName.ToString(),
                                            IsMR= IsMR(),
                                        };

                var totalCount = await filteredCorrectiveActions.CountAsync();

                return new PagedResultDto<GetCorrectiveActionForViewDto>(
                    totalCount,
                    await correctiveActions.ToListAsync()
                );
            }
            else
            {
                var claims = _httpContextAccessor.HttpContext.User.Claims;

                // Extract claims for Application_OrganizationUnits (array of numbers)
                var organizationUnitsClaims = claims
                    .Where(c => c.Type == "Application_OrganizationUnits")
                    .Select(c => JsonConvert.DeserializeObject<IEnumerable<long>>(c.Value))
                    .SelectMany(c => c);
                var parentOrganizationUnitsClaims = claims
                    .Where(c => c.Type == "Application_ParentOrganizationUnits")
                    .Select(c => JsonConvert.DeserializeObject<IEnumerable<long>>(c.Value))
                    .SelectMany(c => c);
                organizationUnitsClaims.Concat(parentOrganizationUnitsClaims).ToList();
                var parentOrganizationUnitClaims = claims
                   .Where(c => c.Type == "Application_UserParentOrganizationUnit")
                   .Select(c => Convert.ToInt64(c.Value));
                organizationUnitsClaims.Concat(parentOrganizationUnitClaims).ToList();


                // Extract claim for Application_OrganizationUnit (single number)
                var singleUnitClaims = claims
                    .Where(c => c.Type == "Application_OrganizationUnit")
                    .Select(c => Convert.ToInt64(c.Value));

                // Combine both lists
                var organizationUnitIds = organizationUnitsClaims.Concat(singleUnitClaims).ToList();

                //using (_unitOfWorkManager.Current.EnableFilter("MayHaveOrganizationUnit"))
                //{
                var filteredCorrectiveActions = _correctiveActionRepository.GetAll()
                                .Include(e => e.InternalAuditScheduleFk)
                                .Include(e => e.ProductionOrganizationUnitFk)
                                .Include(e => e.DocumentManagementFk)
                                .Include(e => e.EquipmentOrganizationUnitFk)
                                .Include(e => e.HRUserFk)
                                .Include(e => e.NCOrganizationUnitFk)
                                .Include(e => e.ReassignUserFk)
                                .Include(e => e.CorrectionAssignedToFk)
                                .Include(e => e.CorrectionVerificationUserFk)
                                .Include(e => e.InvestigationUserFk)
                                .Include(e => e.ReviewAndApproveUserFk)
                                .Include(e => e.CorrectiveUserFk)
                                .Include(e => e.ReviewAndVerificationUserFk)
                                .Include(e => e.CorrectionActionTakekByFk)
                                .Include(e => e.ReviewAndVerficationUserFk)
                                .Include(e => e.ReviewAndApprovedByFk)
                                .Include(e => e.CorrectiveActionByFk)
                                .Include(e => e.SentbackUserFk)
                                .Include(e => e.ActionVerfiedUserFk)
                                .Include(e => e.OrganizationUnitFk)
                                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.CustomerName.Contains(input.Filter) || e.CustomerRepresentative.Contains(input.Filter) || e.CustomerContact.Contains(input.Filter) || e.CustomerEmail.Contains(input.Filter) || e.ProcessDescription.Contains(input.Filter) || e.ProcessLocation.Contains(input.Filter) || e.ProductDescription.Contains(input.Filter) || e.BatchNo.Contains(input.Filter) || e.DesignDescription.Contains(input.Filter) || e.DesignFileNo.Contains(input.Filter) || e.CurrentVersion.Contains(input.Filter) || e.ServiceDescription.Contains(input.Filter) || e.ServiceLocation.Contains(input.Filter) || e.ServiceCustomer.Contains(input.Filter) || e.FieldStaff.Contains(input.Filter) || e.LegalIssue.Contains(input.Filter) || e.ExternalAuthority.Contains(input.Filter) || e.Jurisdiction.Contains(input.Filter) || e.CaseId.Contains(input.Filter) || e.SupplierName.Contains(input.Filter) || e.SupplierContact.Contains(input.Filter) || e.SupplierLocation.Contains(input.Filter) || e.POId.Contains(input.Filter) || e.EquipmentName.Contains(input.Filter) || e.EquipmentId.Contains(input.Filter) || e.EquipmentLocation.Contains(input.Filter) || e.SupplierEmail.Contains(input.Filter) || e.NCSubject.Contains(input.Filter) || e.NCDescription.Contains(input.Filter) || e.NCSignature.Contains(input.Filter) || e.IsAcceptedReason.Contains(input.Filter) || e.MRSignature.Contains(input.Filter) || e.CorrectionDescription.Contains(input.Filter) || e.CorrectionSingature.Contains(input.Filter) || e.ReviewAndVerficationDescription.Contains(input.Filter) || e.ReviewAndVerficationSignature.Contains(input.Filter) || e.InvestigationDescription.Contains(input.Filter) || e.ConclusionReason.Contains(input.Filter) || e.CorrectiveDescription.Contains(input.Filter) || e.RCASignature.Contains(input.Filter) || e.ReviewAndApprovedSignature.Contains(input.Filter) || e.CorrectiveActionComments.Contains(input.Filter) || e.CorrectiveActionSignature.Contains(input.Filter) || e.ActionSignature.Contains(input.Filter))
                                .Where(c => organizationUnitIds.Contains((long)c.NCOrganizationUnitId));

                    //.WhereIf(input.MinNCCategoryIdFilter != null, e => e.NCCategoryId >= input.MinNCCategoryIdFilter)
                    //.WhereIf(input.MaxNCCategoryIdFilter != null, e => e.NCCategoryId <= input.MaxNCCategoryIdFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.CustomerNameFilter),  e => e.CustomerName == input.CustomerNameFilter)
                    //.WhereIf(input.MinCustomerIdFilter != null, e => e.CustomerId >= input.MinCustomerIdFilter)
                    //.WhereIf(input.MaxCustomerIdFilter != null, e => e.CustomerId <= input.MaxCustomerIdFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.CustomerRepresentativeFilter),  e => e.CustomerRepresentative == input.CustomerRepresentativeFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.CustomerContactFilter),  e => e.CustomerContact == input.CustomerContactFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.CustomerEmailFilter),  e => e.CustomerEmail == input.CustomerEmailFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.ProcessDescriptionFilter),  e => e.ProcessDescription == input.ProcessDescriptionFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.ProcessLocationFilter),  e => e.ProcessLocation == input.ProcessLocationFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.ProductDescriptionFilter),  e => e.ProductDescription == input.ProductDescriptionFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.BatchNoFilter),  e => e.BatchNo == input.BatchNoFilter)
                    //.WhereIf(input.MinProductionDateFilter != null, e => e.ProductionDate >= input.MinProductionDateFilter)
                    //.WhereIf(input.MaxProductionDateFilter != null, e => e.ProductionDate <= input.MaxProductionDateFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.DesignDescriptionFilter),  e => e.DesignDescription == input.DesignDescriptionFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.DesignFileNoFilter),  e => e.DesignFileNo == input.DesignFileNoFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.CurrentVersionFilter),  e => e.CurrentVersion == input.CurrentVersionFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.ServiceDescriptionFilter),  e => e.ServiceDescription == input.ServiceDescriptionFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.ServiceLocationFilter),  e => e.ServiceLocation == input.ServiceLocationFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.ServiceCustomerFilter),  e => e.ServiceCustomer == input.ServiceCustomerFilter)
                    //.WhereIf(input.MinDateOfServiceFilter != null, e => e.DateOfService >= input.MinDateOfServiceFilter)
                    //.WhereIf(input.MaxDateOfServiceFilter != null, e => e.DateOfService <= input.MaxDateOfServiceFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.FieldStaffFilter),  e => e.FieldStaff == input.FieldStaffFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.LegalIssueFilter),  e => e.LegalIssue == input.LegalIssueFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.ExternalAuthorityFilter),  e => e.ExternalAuthority == input.ExternalAuthorityFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.JurisdictionFilter),  e => e.Jurisdiction == input.JurisdictionFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.CaseIdFilter),  e => e.CaseId == input.CaseIdFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.SupplierNameFilter),  e => e.SupplierName == input.SupplierNameFilter)
                    //.WhereIf(input.MinSupplierIdFilter != null, e => e.SupplierId >= input.MinSupplierIdFilter)
                    //.WhereIf(input.MaxSupplierIdFilter != null, e => e.SupplierId <= input.MaxSupplierIdFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.SupplierContactFilter),  e => e.SupplierContact == input.SupplierContactFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.SupplierLocationFilter),  e => e.SupplierLocation == input.SupplierLocationFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.POIdFilter),  e => e.POId == input.POIdFilter)
                    //.WhereIf(input.MinDateofProductFilter != null, e => e.DateofProduct >= input.MinDateofProductFilter)
                    //.WhereIf(input.MaxDateofProductFilter != null, e => e.DateofProduct <= input.MaxDateofProductFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.EquipmentNameFilter),  e => e.EquipmentName == input.EquipmentNameFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.EquipmentIdFilter),  e => e.EquipmentId == input.EquipmentIdFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.EquipmentLocationFilter),  e => e.EquipmentLocation == input.EquipmentLocationFilter)
                    //.WhereIf(input.MinEquipmentIssueTypeFilter != null, e => e.EquipmentIssueType >= input.MinEquipmentIssueTypeFilter)
                    //.WhereIf(input.MaxEquipmentIssueTypeFilter != null, e => e.EquipmentIssueType <= input.MaxEquipmentIssueTypeFilter)
                    //.WhereIf(input.MinHSEIssueTypeFilter != null, e => e.HSEIssueType >= input.MinHSEIssueTypeFilter)
                    //.WhereIf(input.MaxHSEIssueTypeFilter != null, e => e.HSEIssueType <= input.MaxHSEIssueTypeFilter)
                    //.WhereIf(input.MinHSEIssueSubTypeFilter != null, e => e.HSEIssueSubType >= input.MinHSEIssueSubTypeFilter)
                    //.WhereIf(input.MaxHSEIssueSubTypeFilter != null, e => e.HSEIssueSubType <= input.MaxHSEIssueSubTypeFilter)
                    //.WhereIf(input.MinEquipmentTypeFilter != null, e => e.EquipmentType >= input.MinEquipmentTypeFilter)
                    //.WhereIf(input.MaxEquipmentTypeFilter != null, e => e.EquipmentType <= input.MaxEquipmentTypeFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.SupplierEmailFilter),  e => e.SupplierEmail == input.SupplierEmailFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.NCSubjectFilter),  e => e.NCSubject == input.NCSubjectFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.NCDescriptionFilter),  e => e.NCDescription == input.NCDescriptionFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.NCSignatureFilter),  e => e.NCSignature == input.NCSignatureFilter)
                    //.WhereIf(input.IsAcceptedFilter > -1,  e => (input.IsAcceptedFilter == 1 && e.IsAccepted) || (input.IsAcceptedFilter == 0 && !e.IsAccepted) )
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.IsAcceptedReasonFilter),  e => e.IsAcceptedReason == input.IsAcceptedReasonFilter)
                    //.WhereIf(input.IsReassignFilter > -1,  e => (input.IsReassignFilter == 1 && e.IsReassign) || (input.IsReassignFilter == 0 && !e.IsReassign) )
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.MRSignatureFilter),  e => e.MRSignature == input.MRSignatureFilter)
                    //.WhereIf(input.MinCorrectionDueDateFilter != null, e => e.CorrectionDueDate >= input.MinCorrectionDueDateFilter)
                    //.WhereIf(input.MaxCorrectionDueDateFilter != null, e => e.CorrectionDueDate <= input.MaxCorrectionDueDateFilter)
                    //.WhereIf(input.MinCorrectionStatusFilter != null, e => e.CorrectionStatus >= input.MinCorrectionStatusFilter)
                    //.WhereIf(input.MaxCorrectionStatusFilter != null, e => e.CorrectionStatus <= input.MaxCorrectionStatusFilter)
                    //.WhereIf(input.MinCorrectionVerificationDueDateFilter != null, e => e.CorrectionVerificationDueDate >= input.MinCorrectionVerificationDueDateFilter)
                    //.WhereIf(input.MaxCorrectionVerificationDueDateFilter != null, e => e.CorrectionVerificationDueDate <= input.MaxCorrectionVerificationDueDateFilter)
                    //.WhereIf(input.MinCorrectionVerificationStatusFilter != null, e => e.CorrectionVerificationStatus >= input.MinCorrectionVerificationStatusFilter)
                    //.WhereIf(input.MaxCorrectionVerificationStatusFilter != null, e => e.CorrectionVerificationStatus <= input.MaxCorrectionVerificationStatusFilter)
                    //.WhereIf(input.MinInvestigationDueDateFilter != null, e => e.InvestigationDueDate >= input.MinInvestigationDueDateFilter)
                    //.WhereIf(input.MaxInvestigationDueDateFilter != null, e => e.InvestigationDueDate <= input.MaxInvestigationDueDateFilter)
                    //.WhereIf(input.MinInvestigationStatusFilter != null, e => e.InvestigationStatus >= input.MinInvestigationStatusFilter)
                    //.WhereIf(input.MaxInvestigationStatusFilter != null, e => e.InvestigationStatus <= input.MaxInvestigationStatusFilter)
                    //.WhereIf(input.MinReviewAndApproveDateFilter != null, e => e.ReviewAndApproveDate >= input.MinReviewAndApproveDateFilter)
                    //.WhereIf(input.MaxReviewAndApproveDateFilter != null, e => e.ReviewAndApproveDate <= input.MaxReviewAndApproveDateFilter)
                    //.WhereIf(input.MinReviewAndApproveStatusFilter != null, e => e.ReviewAndApproveStatus >= input.MinReviewAndApproveStatusFilter)
                    //.WhereIf(input.MaxReviewAndApproveStatusFilter != null, e => e.ReviewAndApproveStatus <= input.MaxReviewAndApproveStatusFilter)
                    //.WhereIf(input.MinCorrectiveDateFilter != null, e => e.CorrectiveDate >= input.MinCorrectiveDateFilter)
                    //.WhereIf(input.MaxCorrectiveDateFilter != null, e => e.CorrectiveDate <= input.MaxCorrectiveDateFilter)
                    //.WhereIf(input.MinCorrectiveStatusFilter != null, e => e.CorrectiveStatus >= input.MinCorrectiveStatusFilter)
                    //.WhereIf(input.MaxCorrectiveStatusFilter != null, e => e.CorrectiveStatus <= input.MaxCorrectiveStatusFilter)
                    //.WhereIf(input.MinReviewAndVerificationDateFilter != null, e => e.ReviewAndVerificationDate >= input.MinReviewAndVerificationDateFilter)
                    //.WhereIf(input.MaxReviewAndVerificationDateFilter != null, e => e.ReviewAndVerificationDate <= input.MaxReviewAndVerificationDateFilter)
                    //.WhereIf(input.MinReviewAndVerificationStatusFilter != null, e => e.ReviewAndVerificationStatus >= input.MinReviewAndVerificationStatusFilter)
                    //.WhereIf(input.MaxReviewAndVerificationStatusFilter != null, e => e.ReviewAndVerificationStatus <= input.MaxReviewAndVerificationStatusFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectionDescriptionFilter),  e => e.CorrectionDescription == input.CorrectionDescriptionFilter)
                    //.WhereIf(input.MinCorrectionImplementationDateFilter != null, e => e.CorrectionImplementationDate >= input.MinCorrectionImplementationDateFilter)
                    //.WhereIf(input.MaxCorrectionImplementationDateFilter != null, e => e.CorrectionImplementationDate <= input.MaxCorrectionImplementationDateFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectionSingatureFilter),  e => e.CorrectionSingature == input.CorrectionSingatureFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.ReviewAndVerficationDescriptionFilter),  e => e.ReviewAndVerficationDescription == input.ReviewAndVerficationDescriptionFilter)
                    //.WhereIf(input.MinReviewAndVerficationDateFilter != null, e => e.ReviewAndVerficationDate >= input.MinReviewAndVerficationDateFilter)
                    //.WhereIf(input.MaxReviewAndVerficationDateFilter != null, e => e.ReviewAndVerficationDate <= input.MaxReviewAndVerficationDateFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.ReviewAndVerficationSignatureFilter),  e => e.ReviewAndVerficationSignature == input.ReviewAndVerficationSignatureFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.InvestigationDescriptionFilter),  e => e.InvestigationDescription == input.InvestigationDescriptionFilter)
                    //.WhereIf(input.MinRCAMethodFilter != null, e => e.RCAMethod >= input.MinRCAMethodFilter)
                    //.WhereIf(input.MaxRCAMethodFilter != null, e => e.RCAMethod <= input.MaxRCAMethodFilter)
                    //.WhereIf(input.IsConclusionFilter > -1,  e => (input.IsConclusionFilter == 1 && e.IsConclusion) || (input.IsConclusionFilter == 0 && !e.IsConclusion) )
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.ConclusionReasonFilter),  e => e.ConclusionReason == input.ConclusionReasonFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectiveDescriptionFilter),  e => e.CorrectiveDescription == input.CorrectiveDescriptionFilter)
                    //.WhereIf(input.IsProposedRequiredFilter > -1,  e => (input.IsProposedRequiredFilter == 1 && e.IsProposedRequired) || (input.IsProposedRequiredFilter == 0 && !e.IsProposedRequired) )
                    //.WhereIf(input.MinStaffSelectionFilter != null, e => e.StaffSelection >= input.MinStaffSelectionFilter)
                    //.WhereIf(input.MaxStaffSelectionFilter != null, e => e.StaffSelection <= input.MaxStaffSelectionFilter)
                    //.WhereIf(input.MinRCADateFilter != null, e => e.RCADate >= input.MinRCADateFilter)
                    //.WhereIf(input.MaxRCADateFilter != null, e => e.RCADate <= input.MaxRCADateFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.RCASignatureFilter),  e => e.RCASignature == input.RCASignatureFilter)
                    //.WhereIf(input.IsReviewAndApprovedFilter > -1,  e => (input.IsReviewAndApprovedFilter == 1 && e.IsReviewAndApproved) || (input.IsReviewAndApprovedFilter == 0 && !e.IsReviewAndApproved) )
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.ReviewAndApprovedSignatureFilter),  e => e.ReviewAndApprovedSignature == input.ReviewAndApprovedSignatureFilter)
                    //.WhereIf(input.MinCorrectiveActionIdFilter != null, e => e.CorrectiveActionId >= input.MinCorrectiveActionIdFilter)
                    //.WhereIf(input.MaxCorrectiveActionIdFilter != null, e => e.CorrectiveActionId <= input.MaxCorrectiveActionIdFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectiveActionCommentsFilter),  e => e.CorrectiveActionComments == input.CorrectiveActionCommentsFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectiveActionSignatureFilter),  e => e.CorrectiveActionSignature == input.CorrectiveActionSignatureFilter)
                    //.WhereIf(input.MinCorrectiveActionDateFilter != null, e => e.CorrectiveActionDate >= input.MinCorrectiveActionDateFilter)
                    //.WhereIf(input.MaxCorrectiveActionDateFilter != null, e => e.CorrectiveActionDate <= input.MaxCorrectiveActionDateFilter)
                    //.WhereIf(input.IsRequiredFilter > -1,  e => (input.IsRequiredFilter == 1 && e.IsRequired) || (input.IsRequiredFilter == 0 && !e.IsRequired) )
                    //.WhereIf(input.IsConcernedFilter > -1,  e => (input.IsConcernedFilter == 1 && e.IsConcerned) || (input.IsConcernedFilter == 0 && !e.IsConcerned) )
                    //.WhereIf(input.IsNotifiedFilter > -1,  e => (input.IsNotifiedFilter == 1 && e.IsNotified) || (input.IsNotifiedFilter == 0 && !e.IsNotified) )
                    //.WhereIf(input.IsEffectiveFilter > -1,  e => (input.IsEffectiveFilter == 1 && e.IsEffective) || (input.IsEffectiveFilter == 0 && !e.IsEffective) )
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.ActionSignatureFilter),  e => e.ActionSignature == input.ActionSignatureFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.NCSourceNameFilter), e => e.NCSourceFk != null && e.NCSourceFk.Name == input.NCSourceNameFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.InternalAuditScheduleAuditPurposeFilter), e => e.InternalAuditScheduleFk != null && e.InternalAuditScheduleFk.AuditPurpose == input.InternalAuditScheduleAuditPurposeFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.ProductionOrganizationUnitFk != null && e.ProductionOrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.DocumentManagementDocumentNameFilter), e => e.DocumentManagementFk != null && e.DocumentManagementFk.DocumentName == input.DocumentManagementDocumentNameFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayName2Filter), e => e.EquipmentOrganizationUnitFk != null && e.EquipmentOrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayName2Filter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.HRUserFk != null && e.HRUserFk.Name == input.UserNameFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayName3Filter), e => e.NCOrganizationUnitFk != null && e.NCOrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayName3Filter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.ReassignUserFk != null && e.ReassignUserFk.Name == input.UserName2Filter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName3Filter), e => e.CorrectionAssignedToFk != null && e.CorrectionAssignedToFk.Name == input.UserName3Filter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName4Filter), e => e.CorrectionVerificationUserFk != null && e.CorrectionVerificationUserFk.Name == input.UserName4Filter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName5Filter), e => e.InvestigationUserFk != null && e.InvestigationUserFk.Name == input.UserName5Filter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName6Filter), e => e.ReviewAndApproveUserFk != null && e.ReviewAndApproveUserFk.Name == input.UserName6Filter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName7Filter), e => e.CorrectiveUserFk != null && e.CorrectiveUserFk.Name == input.UserName7Filter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName8Filter), e => e.ReviewAndVerificationUserFk != null && e.ReviewAndVerificationUserFk.Name == input.UserName8Filter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName9Filter), e => e.CorrectionActionTakekByFk != null && e.CorrectionActionTakekByFk.Name == input.UserName9Filter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName10Filter), e => e.ReviewAndVerficationUserFk != null && e.ReviewAndVerficationUserFk.Name == input.UserName10Filter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName11Filter), e => e.ReviewAndApprovedByFk != null && e.ReviewAndApprovedByFk.Name == input.UserName11Filter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName12Filter), e => e.CorrectiveActionByFk != null && e.CorrectiveActionByFk.Name == input.UserName12Filter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName13Filter), e => e.SentbackUserFk != null && e.SentbackUserFk.Name == input.UserName13Filter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName14Filter), e => e.ActionVerfiedUserFk != null && e.ActionVerfiedUserFk.Name == input.UserName14Filter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayName4Filter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayName4Filter);

                    var pagedAndFilteredCorrectiveActions = filteredCorrectiveActions
                        .OrderBy(input.Sorting ?? "id asc")
                        .PageBy(input);

                var correctiveActions = from o in pagedAndFilteredCorrectiveActions
                                            //join o1 in _lookup_ncSourceRepository.GetAll() on o.NCSourceId equals o1.Id into j1
                                            //from s1 in j1.DefaultIfEmpty()

                                            //join o2 in _lookup_internalAuditScheduleRepository.GetAll() on o.InternalAuditScheduleId equals o2.Id into j2
                                            //from s2 in j2.DefaultIfEmpty()

                                        join o3 in _lookup_organizationUnitRepository.GetAll() on o.ProductionOrganizationUnitId equals o3.Id into j3
                                        from s3 in j3.DefaultIfEmpty()

                                            //join o4 in _lookup_documentManagementRepository.GetAll() on o.DocumentManagementId equals o4.Id into j4
                                            //from s4 in j4.DefaultIfEmpty()

                                        join o5 in _lookup_organizationUnitRepository.GetAll() on o.EquipmentOrganizationUnitId equals o5.Id into j5
                                        from s5 in j5.DefaultIfEmpty()

                                        join o6 in _lookup_userRepository.GetAll() on o.HRUserId equals o6.Id into j6
                                        from s6 in j6.DefaultIfEmpty()

                                        join o7 in _lookup_organizationUnitRepository.GetAll() on o.NCOrganizationUnitId equals o7.Id into j7
                                        from s7 in j7.DefaultIfEmpty()

                                            //join o8 in _lookup_userRepository.GetAll() on o.ReassignUserId equals o8.Id into j8
                                            //from s8 in j8.DefaultIfEmpty()

                                            //join o9 in _lookup_userRepository.GetAll() on o.CorrectionAssignedTo equals o9.Id into j9
                                            //from s9 in j9.DefaultIfEmpty()

                                            //join o10 in _lookup_userRepository.GetAll() on o.CorrectionVerificationUserID equals o10.Id into j10
                                            //from s10 in j10.DefaultIfEmpty()

                                            //join o11 in _lookup_userRepository.GetAll() on o.InvestigationUserId equals o11.Id into j11
                                            //from s11 in j11.DefaultIfEmpty()

                                            //join o12 in _lookup_userRepository.GetAll() on o.ReviewAndApproveUserId equals o12.Id into j12
                                            //from s12 in j12.DefaultIfEmpty()

                                            //join o13 in _lookup_userRepository.GetAll() on o.CorrectiveUserId equals o13.Id into j13
                                            //from s13 in j13.DefaultIfEmpty()

                                            //join o14 in _lookup_userRepository.GetAll() on o.ReviewAndVerificationUserId equals o14.Id into j14
                                            //from s14 in j14.DefaultIfEmpty()

                                            //join o15 in _lookup_userRepository.GetAll() on o.CorrectionActionTakekById equals o15.Id into j15
                                            //from s15 in j15.DefaultIfEmpty()

                                            //join o16 in _lookup_userRepository.GetAll() on o.ReviewAndVerficationUserId equals o16.Id into j16
                                            //from s16 in j16.DefaultIfEmpty()

                                            //join o17 in _lookup_userRepository.GetAll() on o.ReviewAndApprovedById equals o17.Id into j17
                                            //from s17 in j17.DefaultIfEmpty()

                                            //join o18 in _lookup_userRepository.GetAll() on o.CorrectiveActionById equals o18.Id into j18
                                            //from s18 in j18.DefaultIfEmpty()

                                            //join o19 in _lookup_userRepository.GetAll() on o.SentbackUserId equals o19.Id into j19
                                            //from s19 in j19.DefaultIfEmpty()

                                            //join o20 in _lookup_userRepository.GetAll() on o.ActionVerfiedUserId equals o20.Id into j20
                                            //from s20 in j20.DefaultIfEmpty()

                                            //join o21 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o21.Id into j21
                                            //from s21 in j21.DefaultIfEmpty()
                                        join o15 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o15.Id into j15
                                        from s15 in j15.DefaultIfEmpty()
                                        select new GetCorrectiveActionForViewDto()
                                        {
                                            CorrectiveAction = new CorrectiveActionDto
                                            {
                                                AutoCode = o.AutoCode,
                                                NCCategoryId = o.NCCategoryId,
                                                CustomerName = o.CustomerName,
                                                CustomerId = o.CustomerId,
                                                CustomerRepresentative = o.CustomerRepresentative,
                                                CustomerContact = o.CustomerContact,
                                                CustomerEmail = o.CustomerEmail,
                                                ProcessDescription = o.ProcessDescription,
                                                ProcessLocation = o.ProcessLocation,
                                                ProductDescription = o.ProductDescription,
                                                BatchNo = o.BatchNo,
                                                ProductionDate = o.ProductionDate,
                                                DesignDescription = o.DesignDescription,
                                                DesignFileNo = o.DesignFileNo,
                                                CurrentVersion = o.CurrentVersion,
                                                ServiceDescription = o.ServiceDescription,
                                                ServiceLocation = o.ServiceLocation,
                                                ServiceCustomer = o.ServiceCustomer,
                                                DateOfService = o.DateOfService,
                                                FieldStaff = o.FieldStaff,
                                                LegalIssue = o.LegalIssue,
                                                ExternalAuthority = o.ExternalAuthority,
                                                Jurisdiction = o.Jurisdiction,
                                                CaseId = o.CaseId,
                                                SupplierName = o.SupplierName,
                                                SupplierId = o.SupplierId,
                                                SupplierContact = o.SupplierContact,
                                                SupplierLocation = o.SupplierLocation,
                                                POId = o.POId,
                                                DateofProduct = o.DateofProduct,
                                                EquipmentName = o.EquipmentName,
                                                EquipmentId = o.EquipmentId,
                                                EquipmentLocation = o.EquipmentLocation,
                                                EquipmentIssueType = o.EquipmentIssueType,
                                                HSEIssueType = o.HSEIssueType,
                                                HSEIssueSubType = o.HSEIssueSubType,
                                                EquipmentType = o.EquipmentType,
                                                SupplierEmail = o.SupplierEmail,
                                                NCSubject = o.NCSubject,
                                                NCDescription = o.NCDescription,
                                                NCSignature = o.NCSignature,
                                                IsAccepted = o.IsAccepted,
                                                IsAcceptedReason = o.IsAcceptedReason,
                                                IsReassign = o.IsReassign,
                                                MRSignature = o.MRSignature,
                                                CorrectionDueDate = o.CorrectionDueDate,
                                                CorrectionStatus = o.CorrectionStatus,
                                                CorrectionVerificationDueDate = o.CorrectionVerificationDueDate,
                                                CorrectionVerificationStatus = o.CorrectionVerificationStatus,
                                                InvestigationDueDate = o.InvestigationDueDate,
                                                InvestigationStatus = o.InvestigationStatus,
                                                ReviewAndApproveDate = o.ReviewAndApproveDate,
                                                ReviewAndApproveStatus = o.ReviewAndApproveStatus,
                                                CorrectiveDate = o.CorrectiveDate,
                                                CorrectiveStatus = o.CorrectiveStatus,
                                                ReviewAndVerificationDate = o.ReviewAndVerificationDate,
                                                ReviewAndVerificationStatus = o.ReviewAndVerificationStatus,
                                                CorrectionDescription = o.CorrectionDescription,
                                                CorrectionImplementationDate = o.CorrectionImplementationDate,
                                                CorrectionSingature = o.CorrectionSingature,
                                                ReviewAndVerficationDescription = o.ReviewAndVerficationDescription,
                                                ReviewAndVerficationDate = o.ReviewAndVerficationDate,
                                                ReviewAndVerficationSignature = o.ReviewAndVerficationSignature,
                                                InvestigationDescription = o.InvestigationDescription,
                                                RCAMethod = o.RCAMethod,
                                                IsConclusion = o.IsConclusion,
                                                ConclusionReason = o.ConclusionReason,
                                                CorrectiveDescription = o.CorrectiveDescription,
                                                IsProposedRequired = o.IsProposedRequired,
                                                RCADate = o.RCADate,
                                                RCASignature = o.RCASignature,
                                                IsReviewAndApproved = o.IsReviewAndApproved,
                                                ReviewAndApprovedSignature = o.ReviewAndApprovedSignature,
                                                CorrectiveActionId = o.CorrectiveActionId,
                                                CorrectiveActionComments = o.CorrectiveActionComments,
                                                CorrectiveActionSignature = o.CorrectiveActionSignature,
                                                CorrectiveActionDate = o.CorrectiveActionDate,
                                                IsRequired = o.IsRequired,
                                                IsConcerned = o.IsConcerned,
                                                IsNotified = o.IsNotified,
                                                IsEffective = o.IsEffective,
                                                ActionSignature = o.ActionSignature,
                                                Id = o.Id,
                                                Status = o.Status,
                                                CreationTime = o.CreationTime,
                                                CreatorUserId = o.CreatorUserId

                                            },
                                            //    InternalAuditScheduleAuditPurpose = s2 == null || s2.AuditPurpose == null ? "" : s2.AuditPurpose.ToString(),
                                            OrganizationUnitDisplayName = s3 == null || s3.DisplayName == null ? "" : s3.DisplayName.ToString(),
                                            //     DocumentManagementDocumentName = s4 == null || s4.DocumentName == null ? "" : s4.DocumentName.ToString(),
                                            OrganizationUnitDisplayName2 = s5 == null || s5.DisplayName == null ? "" : s5.DisplayName.ToString(),
                                            UserName = s6 == null || s6.Name == null ? "" : s6.Name.ToString(),
                                            OrganizationUnitDisplayName3 = s7 == null || s7.DisplayName == null ? "" : s7.DisplayName.ToString(),
                                            //UserName2 = s8 == null || s8.Name == null ? "" : s8.Name.ToString(),
                                            //UserName3 = s9 == null || s9.Name == null ? "" : s9.Name.ToString(),
                                            //UserName4 = s10 == null || s10.Name == null ? "" : s10.Name.ToString(),
                                            //UserName5 = s11 == null || s11.Name == null ? "" : s11.Name.ToString(),
                                            //UserName6 = s12 == null || s12.Name == null ? "" : s12.Name.ToString(),
                                            //UserName7 = s13 == null || s13.Name == null ? "" : s13.Name.ToString(),
                                            //UserName8 = s14 == null || s14.Name == null ? "" : s14.Name.ToString(),
                                            UserName9 = s15 == null || s15.FullName == null ? "" : s15.FullName.ToString(),
                                            //UserName10 = s16 == null || s16.Name == null ? "" : s16.Name.ToString(),
                                            //UserName11 = s17 == null || s17.Name == null ? "" : s17.Name.ToString(),
                                            //UserName12 = s18 == null || s18.Name == null ? "" : s18.Name.ToString(),
                                            //UserName13 = s19 == null || s19.Name == null ? "" : s19.Name.ToString(),
                                            //UserName14 = s20 == null || s20.Name == null ? "" : s20.Name.ToString(),
                                            //OrganizationUnitDisplayName4 = s21 == null || s21.DisplayName == null ? "" : s21.DisplayName.ToString(),
                                            IsMR = IsMR(),
                                        };

                var totalCount = await filteredCorrectiveActions.CountAsync();

                    return new PagedResultDto<GetCorrectiveActionForViewDto>(
                        totalCount,
                        await correctiveActions.ToListAsync()
                    );
            //    }


            }

        }

        public async Task<PagedResultDto<GetCorrectiveActionForViewDto>> GetAllIncident(GetAllCorrectiveActionsInput input)
        {
            //using (CurrentUnitOfWork.DisableFilter("PersonFilter", "personId", 42))
            //{
            //    var phones = _phoneRepository.GetAllList();
            //    //...
            //}
            if (await UserManager.IsInRoleAsync(await UserManager.FindByIdAsync(AbpSession.UserId.ToString()), "Admin"))
            {
                var filteredCorrectiveActions = _correctiveActionRepository.GetAll()
                      .Include(e => e.InternalAuditScheduleFk)
                      .Include(e => e.ProductionOrganizationUnitFk)
                      .Include(e => e.DocumentManagementFk)
                      .Include(e => e.EquipmentOrganizationUnitFk)
                      .Include(e => e.HRUserFk)
                      .Include(e => e.NCOrganizationUnitFk)
                      .Include(e => e.ReassignUserFk)
                      .Include(e => e.CorrectionAssignedToFk)
                      .Include(e => e.CorrectionVerificationUserFk)
                      .Include(e => e.InvestigationUserFk)
                      .Include(e => e.ReviewAndApproveUserFk)
                      .Include(e => e.CorrectiveUserFk)
                      .Include(e => e.ReviewAndVerificationUserFk)
                      .Include(e => e.CorrectionActionTakekByFk)
                      .Include(e => e.ReviewAndVerficationUserFk)
                      .Include(e => e.ReviewAndApprovedByFk)
                      .Include(e => e.CorrectiveActionByFk)
                      .Include(e => e.SentbackUserFk)
                      .Include(e => e.ActionVerfiedUserFk)
                      .Include(e => e.OrganizationUnitFk)
                      .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.CustomerName.Contains(input.Filter) || e.CustomerRepresentative.Contains(input.Filter) || e.CustomerContact.Contains(input.Filter) || e.CustomerEmail.Contains(input.Filter) || e.ProcessDescription.Contains(input.Filter) || e.ProcessLocation.Contains(input.Filter) || e.ProductDescription.Contains(input.Filter) || e.BatchNo.Contains(input.Filter) || e.DesignDescription.Contains(input.Filter) || e.DesignFileNo.Contains(input.Filter) || e.CurrentVersion.Contains(input.Filter) || e.ServiceDescription.Contains(input.Filter) || e.ServiceLocation.Contains(input.Filter) || e.ServiceCustomer.Contains(input.Filter) || e.FieldStaff.Contains(input.Filter) || e.LegalIssue.Contains(input.Filter) || e.ExternalAuthority.Contains(input.Filter) || e.Jurisdiction.Contains(input.Filter) || e.CaseId.Contains(input.Filter) || e.SupplierName.Contains(input.Filter) || e.SupplierContact.Contains(input.Filter) || e.SupplierLocation.Contains(input.Filter) || e.POId.Contains(input.Filter) || e.EquipmentName.Contains(input.Filter) || e.EquipmentId.Contains(input.Filter) || e.EquipmentLocation.Contains(input.Filter) || e.SupplierEmail.Contains(input.Filter) || e.NCSubject.Contains(input.Filter) || e.NCDescription.Contains(input.Filter) || e.NCSignature.Contains(input.Filter) || e.IsAcceptedReason.Contains(input.Filter) || e.MRSignature.Contains(input.Filter) || e.CorrectionDescription.Contains(input.Filter) || e.CorrectionSingature.Contains(input.Filter) || e.ReviewAndVerficationDescription.Contains(input.Filter) || e.ReviewAndVerficationSignature.Contains(input.Filter) || e.InvestigationDescription.Contains(input.Filter) || e.ConclusionReason.Contains(input.Filter) || e.CorrectiveDescription.Contains(input.Filter) || e.RCASignature.Contains(input.Filter) || e.ReviewAndApprovedSignature.Contains(input.Filter) || e.CorrectiveActionComments.Contains(input.Filter) || e.CorrectiveActionSignature.Contains(input.Filter) || e.ActionSignature.Contains(input.Filter))
                      .Where(c => c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Risk);

                var pagedAndFilteredCorrectiveActions = filteredCorrectiveActions
                    .OrderBy(input.Sorting ?? "id asc")
                    .PageBy(input);

                var correctiveActions = from o in pagedAndFilteredCorrectiveActions
                                            //join o1 in _lookup_ncSourceRepository.GetAll() on o.NCSourceId equals o1.Id into j1
                                            //from s1 in j1.DefaultIfEmpty()

                                        join o2 in _lookup_internalAuditScheduleRepository.GetAll() on o.InternalAuditScheduleId equals o2.Id into j2
                                        from s2 in j2.DefaultIfEmpty()

                                        join o3 in _lookup_organizationUnitRepository.GetAll() on o.ProductionOrganizationUnitId equals o3.Id into j3
                                        from s3 in j3.DefaultIfEmpty()

                                        join o4 in _lookup_documentManagementRepository.GetAll() on o.DocumentManagementId equals o4.Id into j4
                                        from s4 in j4.DefaultIfEmpty()

                                        join o5 in _lookup_organizationUnitRepository.GetAll() on o.EquipmentOrganizationUnitId equals o5.Id into j5
                                        from s5 in j5.DefaultIfEmpty()

                                        join o6 in _lookup_userRepository.GetAll() on o.HRUserId equals o6.Id into j6
                                        from s6 in j6.DefaultIfEmpty()

                                        join o7 in _lookup_organizationUnitRepository.GetAll() on o.NCOrganizationUnitId equals o7.Id into j7
                                        from s7 in j7.DefaultIfEmpty()

                                        join o8 in _lookup_userRepository.GetAll() on o.ReassignUserId equals o8.Id into j8
                                        from s8 in j8.DefaultIfEmpty()

                                        join o9 in _lookup_userRepository.GetAll() on o.CorrectionAssignedTo equals o9.Id into j9
                                        from s9 in j9.DefaultIfEmpty()

                                        join o10 in _lookup_userRepository.GetAll() on o.CorrectionVerificationUserID equals o10.Id into j10
                                        from s10 in j10.DefaultIfEmpty()

                                        join o11 in _lookup_userRepository.GetAll() on o.InvestigationUserId equals o11.Id into j11
                                        from s11 in j11.DefaultIfEmpty()

                                        join o12 in _lookup_userRepository.GetAll() on o.ReviewAndApproveUserId equals o12.Id into j12
                                        from s12 in j12.DefaultIfEmpty()

                                        join o13 in _lookup_userRepository.GetAll() on o.CorrectiveUserId equals o13.Id into j13
                                        from s13 in j13.DefaultIfEmpty()

                                        join o14 in _lookup_userRepository.GetAll() on o.ReviewAndVerificationUserId equals o14.Id into j14
                                        from s14 in j14.DefaultIfEmpty()

                                        join o15 in _lookup_userRepository.GetAll() on o.CorrectionActionTakekById equals o15.Id into j15
                                        from s15 in j15.DefaultIfEmpty()

                                        join o16 in _lookup_userRepository.GetAll() on o.ReviewAndVerficationUserId equals o16.Id into j16
                                        from s16 in j16.DefaultIfEmpty()

                                        join o17 in _lookup_userRepository.GetAll() on o.ReviewAndApprovedById equals o17.Id into j17
                                        from s17 in j17.DefaultIfEmpty()

                                        join o18 in _lookup_userRepository.GetAll() on o.CorrectiveActionById equals o18.Id into j18
                                        from s18 in j18.DefaultIfEmpty()

                                        join o19 in _lookup_userRepository.GetAll() on o.SentbackUserId equals o19.Id into j19
                                        from s19 in j19.DefaultIfEmpty()

                                        join o20 in _lookup_userRepository.GetAll() on o.ActionVerfiedUserId equals o20.Id into j20
                                        from s20 in j20.DefaultIfEmpty()

                                        join o21 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o21.Id into j21
                                        from s21 in j21.DefaultIfEmpty()

                                        select new GetCorrectiveActionForViewDto()
                                        {
                                            CorrectiveAction = new CorrectiveActionDto
                                            {
                                                AutoCode = o.AutoCode,
                                                NCCategoryId = o.NCCategoryId,
                                                CustomerName = o.CustomerName,
                                                CustomerId = o.CustomerId,
                                                CustomerRepresentative = o.CustomerRepresentative,
                                                CustomerContact = o.CustomerContact,
                                                CustomerEmail = o.CustomerEmail,
                                                ProcessDescription = o.ProcessDescription,
                                                ProcessLocation = o.ProcessLocation,
                                                ProductDescription = o.ProductDescription,
                                                BatchNo = o.BatchNo,
                                                ProductionDate = o.ProductionDate,
                                                DesignDescription = o.DesignDescription,
                                                DesignFileNo = o.DesignFileNo,
                                                CurrentVersion = o.CurrentVersion,
                                                ServiceDescription = o.ServiceDescription,
                                                ServiceLocation = o.ServiceLocation,
                                                ServiceCustomer = o.ServiceCustomer,
                                                DateOfService = o.DateOfService,
                                                FieldStaff = o.FieldStaff,
                                                LegalIssue = o.LegalIssue,
                                                ExternalAuthority = o.ExternalAuthority,
                                                Jurisdiction = o.Jurisdiction,
                                                CaseId = o.CaseId,
                                                SupplierName = o.SupplierName,
                                                SupplierId = o.SupplierId,
                                                SupplierContact = o.SupplierContact,
                                                SupplierLocation = o.SupplierLocation,
                                                POId = o.POId,
                                                DateofProduct = o.DateofProduct,
                                                EquipmentName = o.EquipmentName,
                                                EquipmentId = o.EquipmentId,
                                                EquipmentLocation = o.EquipmentLocation,
                                                EquipmentIssueType = o.EquipmentIssueType,
                                                HSEIssueType = o.HSEIssueType,
                                                HSEIssueSubType = o.HSEIssueSubType,
                                                EquipmentType = o.EquipmentType,
                                                SupplierEmail = o.SupplierEmail,
                                                NCSubject = o.NCSubject,
                                                NCDescription = o.NCDescription,
                                                NCSignature = o.NCSignature,
                                                IsAccepted = o.IsAccepted,
                                                IsAcceptedReason = o.IsAcceptedReason,
                                                IsReassign = o.IsReassign,
                                                MRSignature = o.MRSignature,
                                                CorrectionDueDate = o.CorrectionDueDate,
                                                CorrectionStatus = o.CorrectionStatus,
                                                CorrectionVerificationDueDate = o.CorrectionVerificationDueDate,
                                                CorrectionVerificationStatus = o.CorrectionVerificationStatus,
                                                InvestigationDueDate = o.InvestigationDueDate,
                                                InvestigationStatus = o.InvestigationStatus,
                                                ReviewAndApproveDate = o.ReviewAndApproveDate,
                                                ReviewAndApproveStatus = o.ReviewAndApproveStatus,
                                                CorrectiveDate = o.CorrectiveDate,
                                                CorrectiveStatus = o.CorrectiveStatus,
                                                ReviewAndVerificationDate = o.ReviewAndVerificationDate,
                                                ReviewAndVerificationStatus = o.ReviewAndVerificationStatus,
                                                CorrectionDescription = o.CorrectionDescription,
                                                CorrectionImplementationDate = o.CorrectionImplementationDate,
                                                CorrectionSingature = o.CorrectionSingature,
                                                ReviewAndVerficationDescription = o.ReviewAndVerficationDescription,
                                                ReviewAndVerficationDate = o.ReviewAndVerficationDate,
                                                ReviewAndVerficationSignature = o.ReviewAndVerficationSignature,
                                                InvestigationDescription = o.InvestigationDescription,
                                                RCAMethod = o.RCAMethod,
                                                IsConclusion = o.IsConclusion,
                                                ConclusionReason = o.ConclusionReason,
                                                CorrectiveDescription = o.CorrectiveDescription,
                                                IsProposedRequired = o.IsProposedRequired,
                                                RCADate = o.RCADate,
                                                RCASignature = o.RCASignature,
                                                IsReviewAndApproved = o.IsReviewAndApproved,
                                                ReviewAndApprovedSignature = o.ReviewAndApprovedSignature,
                                                CorrectiveActionId = o.CorrectiveActionId,
                                                CorrectiveActionComments = o.CorrectiveActionComments,
                                                CorrectiveActionSignature = o.CorrectiveActionSignature,
                                                CorrectiveActionDate = o.CorrectiveActionDate,
                                                IsRequired = o.IsRequired,
                                                IsConcerned = o.IsConcerned,
                                                IsNotified = o.IsNotified,
                                                IsEffective = o.IsEffective,
                                                ActionSignature = o.ActionSignature,
                                                Id = o.Id,
                                                Status = o.Status,
                                                CreationTime = o.CreationTime

                                            },
                                            InternalAuditScheduleAuditPurpose = s2 == null || s2.AuditPurpose == null ? "" : s2.AuditPurpose.ToString(),
                                            OrganizationUnitDisplayName = s3 == null || s3.DisplayName == null ? "" : s3.DisplayName.ToString(),
                                            DocumentManagementDocumentName = s4 == null || s4.DocumentName == null ? "" : s4.DocumentName.ToString(),
                                            OrganizationUnitDisplayName2 = s5 == null || s5.DisplayName == null ? "" : s5.DisplayName.ToString(),
                                            UserName = s6 == null || s6.Name == null ? "" : s6.Name.ToString(),
                                            OrganizationUnitDisplayName3 = s7 == null || s7.DisplayName == null ? "" : s7.DisplayName.ToString(),
                                            UserName2 = s8 == null || s8.Name == null ? "" : s8.Name.ToString(),
                                            UserName3 = s9 == null || s9.Name == null ? "" : s9.Name.ToString(),
                                            UserName4 = s10 == null || s10.Name == null ? "" : s10.Name.ToString(),
                                            UserName5 = s11 == null || s11.Name == null ? "" : s11.Name.ToString(),
                                            UserName6 = s12 == null || s12.Name == null ? "" : s12.Name.ToString(),
                                            UserName7 = s13 == null || s13.Name == null ? "" : s13.Name.ToString(),
                                            UserName8 = s14 == null || s14.Name == null ? "" : s14.Name.ToString(),
                                            UserName9 = s15 == null || s15.Name == null ? "" : s15.Name.ToString(),
                                            UserName10 = s16 == null || s16.Name == null ? "" : s16.Name.ToString(),
                                            UserName11 = s17 == null || s17.Name == null ? "" : s17.Name.ToString(),
                                            UserName12 = s18 == null || s18.Name == null ? "" : s18.Name.ToString(),
                                            UserName13 = s19 == null || s19.Name == null ? "" : s19.Name.ToString(),
                                            UserName14 = s20 == null || s20.Name == null ? "" : s20.Name.ToString(),
                                            OrganizationUnitDisplayName4 = s21 == null || s21.DisplayName == null ? "" : s21.DisplayName.ToString()
                                        };

                var totalCount = await filteredCorrectiveActions.CountAsync();

                return new PagedResultDto<GetCorrectiveActionForViewDto>(
                    totalCount,
                    await correctiveActions.ToListAsync()
                );


            }
            else
            {


                using (_unitOfWorkManager.Current.EnableFilter("MayHaveOrganizationUnit"))
                {
                    var filteredCorrectiveActions = _correctiveActionRepository.GetAll()
                           .Include(e => e.InternalAuditScheduleFk)
                           .Include(e => e.ProductionOrganizationUnitFk)
                           .Include(e => e.DocumentManagementFk)
                           .Include(e => e.EquipmentOrganizationUnitFk)
                           .Include(e => e.HRUserFk)
                           .Include(e => e.NCOrganizationUnitFk)
                           .Include(e => e.ReassignUserFk)
                           .Include(e => e.CorrectionAssignedToFk)
                           .Include(e => e.CorrectionVerificationUserFk)
                           .Include(e => e.InvestigationUserFk)
                           .Include(e => e.ReviewAndApproveUserFk)
                           .Include(e => e.CorrectiveUserFk)
                           .Include(e => e.ReviewAndVerificationUserFk)
                           .Include(e => e.CorrectionActionTakekByFk)
                           .Include(e => e.ReviewAndVerficationUserFk)
                           .Include(e => e.ReviewAndApprovedByFk)
                           .Include(e => e.CorrectiveActionByFk)
                           .Include(e => e.SentbackUserFk)
                           .Include(e => e.ActionVerfiedUserFk)
                           .Include(e => e.OrganizationUnitFk)
                           .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.CustomerName.Contains(input.Filter) || e.CustomerRepresentative.Contains(input.Filter) || e.CustomerContact.Contains(input.Filter) || e.CustomerEmail.Contains(input.Filter) || e.ProcessDescription.Contains(input.Filter) || e.ProcessLocation.Contains(input.Filter) || e.ProductDescription.Contains(input.Filter) || e.BatchNo.Contains(input.Filter) || e.DesignDescription.Contains(input.Filter) || e.DesignFileNo.Contains(input.Filter) || e.CurrentVersion.Contains(input.Filter) || e.ServiceDescription.Contains(input.Filter) || e.ServiceLocation.Contains(input.Filter) || e.ServiceCustomer.Contains(input.Filter) || e.FieldStaff.Contains(input.Filter) || e.LegalIssue.Contains(input.Filter) || e.ExternalAuthority.Contains(input.Filter) || e.Jurisdiction.Contains(input.Filter) || e.CaseId.Contains(input.Filter) || e.SupplierName.Contains(input.Filter) || e.SupplierContact.Contains(input.Filter) || e.SupplierLocation.Contains(input.Filter) || e.POId.Contains(input.Filter) || e.EquipmentName.Contains(input.Filter) || e.EquipmentId.Contains(input.Filter) || e.EquipmentLocation.Contains(input.Filter) || e.SupplierEmail.Contains(input.Filter) || e.NCSubject.Contains(input.Filter) || e.NCDescription.Contains(input.Filter) || e.NCSignature.Contains(input.Filter) || e.IsAcceptedReason.Contains(input.Filter) || e.MRSignature.Contains(input.Filter) || e.CorrectionDescription.Contains(input.Filter) || e.CorrectionSingature.Contains(input.Filter) || e.ReviewAndVerficationDescription.Contains(input.Filter) || e.ReviewAndVerficationSignature.Contains(input.Filter) || e.InvestigationDescription.Contains(input.Filter) || e.ConclusionReason.Contains(input.Filter) || e.CorrectiveDescription.Contains(input.Filter) || e.RCASignature.Contains(input.Filter) || e.ReviewAndApprovedSignature.Contains(input.Filter) || e.CorrectiveActionComments.Contains(input.Filter) || e.CorrectiveActionSignature.Contains(input.Filter) || e.ActionSignature.Contains(input.Filter))
                           .Where(c => c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Risk);

                    var pagedAndFilteredCorrectiveActions = filteredCorrectiveActions
                        .OrderBy(input.Sorting ?? "id asc")
                        .PageBy(input);

                    var correctiveActions = from o in pagedAndFilteredCorrectiveActions
                                                //join o1 in _lookup_ncSourceRepository.GetAll() on o.NCSourceId equals o1.Id into j1
                                                //from s1 in j1.DefaultIfEmpty()

                                            join o2 in _lookup_internalAuditScheduleRepository.GetAll() on o.InternalAuditScheduleId equals o2.Id into j2
                                            from s2 in j2.DefaultIfEmpty()

                                            join o3 in _lookup_organizationUnitRepository.GetAll() on o.ProductionOrganizationUnitId equals o3.Id into j3
                                            from s3 in j3.DefaultIfEmpty()

                                            join o4 in _lookup_documentManagementRepository.GetAll() on o.DocumentManagementId equals o4.Id into j4
                                            from s4 in j4.DefaultIfEmpty()

                                            join o5 in _lookup_organizationUnitRepository.GetAll() on o.EquipmentOrganizationUnitId equals o5.Id into j5
                                            from s5 in j5.DefaultIfEmpty()

                                            join o6 in _lookup_userRepository.GetAll() on o.HRUserId equals o6.Id into j6
                                            from s6 in j6.DefaultIfEmpty()

                                            join o7 in _lookup_organizationUnitRepository.GetAll() on o.NCOrganizationUnitId equals o7.Id into j7
                                            from s7 in j7.DefaultIfEmpty()

                                            join o8 in _lookup_userRepository.GetAll() on o.ReassignUserId equals o8.Id into j8
                                            from s8 in j8.DefaultIfEmpty()

                                            join o9 in _lookup_userRepository.GetAll() on o.CorrectionAssignedTo equals o9.Id into j9
                                            from s9 in j9.DefaultIfEmpty()

                                            join o10 in _lookup_userRepository.GetAll() on o.CorrectionVerificationUserID equals o10.Id into j10
                                            from s10 in j10.DefaultIfEmpty()

                                            join o11 in _lookup_userRepository.GetAll() on o.InvestigationUserId equals o11.Id into j11
                                            from s11 in j11.DefaultIfEmpty()

                                            join o12 in _lookup_userRepository.GetAll() on o.ReviewAndApproveUserId equals o12.Id into j12
                                            from s12 in j12.DefaultIfEmpty()

                                            join o13 in _lookup_userRepository.GetAll() on o.CorrectiveUserId equals o13.Id into j13
                                            from s13 in j13.DefaultIfEmpty()

                                            join o14 in _lookup_userRepository.GetAll() on o.ReviewAndVerificationUserId equals o14.Id into j14
                                            from s14 in j14.DefaultIfEmpty()

                                            join o15 in _lookup_userRepository.GetAll() on o.CorrectionActionTakekById equals o15.Id into j15
                                            from s15 in j15.DefaultIfEmpty()

                                            join o16 in _lookup_userRepository.GetAll() on o.ReviewAndVerficationUserId equals o16.Id into j16
                                            from s16 in j16.DefaultIfEmpty()

                                            join o17 in _lookup_userRepository.GetAll() on o.ReviewAndApprovedById equals o17.Id into j17
                                            from s17 in j17.DefaultIfEmpty()

                                            join o18 in _lookup_userRepository.GetAll() on o.CorrectiveActionById equals o18.Id into j18
                                            from s18 in j18.DefaultIfEmpty()

                                            join o19 in _lookup_userRepository.GetAll() on o.SentbackUserId equals o19.Id into j19
                                            from s19 in j19.DefaultIfEmpty()

                                            join o20 in _lookup_userRepository.GetAll() on o.ActionVerfiedUserId equals o20.Id into j20
                                            from s20 in j20.DefaultIfEmpty()

                                            join o21 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o21.Id into j21
                                            from s21 in j21.DefaultIfEmpty()

                                            select new GetCorrectiveActionForViewDto()
                                            {
                                                CorrectiveAction = new CorrectiveActionDto
                                                {
                                                    AutoCode = o.AutoCode,
                                                    NCCategoryId = o.NCCategoryId,
                                                    CustomerName = o.CustomerName,
                                                    CustomerId = o.CustomerId,
                                                    CustomerRepresentative = o.CustomerRepresentative,
                                                    CustomerContact = o.CustomerContact,
                                                    CustomerEmail = o.CustomerEmail,
                                                    ProcessDescription = o.ProcessDescription,
                                                    ProcessLocation = o.ProcessLocation,
                                                    ProductDescription = o.ProductDescription,
                                                    BatchNo = o.BatchNo,
                                                    ProductionDate = o.ProductionDate,
                                                    DesignDescription = o.DesignDescription,
                                                    DesignFileNo = o.DesignFileNo,
                                                    CurrentVersion = o.CurrentVersion,
                                                    ServiceDescription = o.ServiceDescription,
                                                    ServiceLocation = o.ServiceLocation,
                                                    ServiceCustomer = o.ServiceCustomer,
                                                    DateOfService = o.DateOfService,
                                                    FieldStaff = o.FieldStaff,
                                                    LegalIssue = o.LegalIssue,
                                                    ExternalAuthority = o.ExternalAuthority,
                                                    Jurisdiction = o.Jurisdiction,
                                                    CaseId = o.CaseId,
                                                    SupplierName = o.SupplierName,
                                                    SupplierId = o.SupplierId,
                                                    SupplierContact = o.SupplierContact,
                                                    SupplierLocation = o.SupplierLocation,
                                                    POId = o.POId,
                                                    DateofProduct = o.DateofProduct,
                                                    EquipmentName = o.EquipmentName,
                                                    EquipmentId = o.EquipmentId,
                                                    EquipmentLocation = o.EquipmentLocation,
                                                    EquipmentIssueType = o.EquipmentIssueType,
                                                    HSEIssueType = o.HSEIssueType,
                                                    HSEIssueSubType = o.HSEIssueSubType,
                                                    EquipmentType = o.EquipmentType,
                                                    SupplierEmail = o.SupplierEmail,
                                                    NCSubject = o.NCSubject,
                                                    NCDescription = o.NCDescription,
                                                    NCSignature = o.NCSignature,
                                                    IsAccepted = o.IsAccepted,
                                                    IsAcceptedReason = o.IsAcceptedReason,
                                                    IsReassign = o.IsReassign,
                                                    MRSignature = o.MRSignature,
                                                    CorrectionDueDate = o.CorrectionDueDate,
                                                    CorrectionStatus = o.CorrectionStatus,
                                                    CorrectionVerificationDueDate = o.CorrectionVerificationDueDate,
                                                    CorrectionVerificationStatus = o.CorrectionVerificationStatus,
                                                    InvestigationDueDate = o.InvestigationDueDate,
                                                    InvestigationStatus = o.InvestigationStatus,
                                                    ReviewAndApproveDate = o.ReviewAndApproveDate,
                                                    ReviewAndApproveStatus = o.ReviewAndApproveStatus,
                                                    CorrectiveDate = o.CorrectiveDate,
                                                    CorrectiveStatus = o.CorrectiveStatus,
                                                    ReviewAndVerificationDate = o.ReviewAndVerificationDate,
                                                    ReviewAndVerificationStatus = o.ReviewAndVerificationStatus,
                                                    CorrectionDescription = o.CorrectionDescription,
                                                    CorrectionImplementationDate = o.CorrectionImplementationDate,
                                                    CorrectionSingature = o.CorrectionSingature,
                                                    ReviewAndVerficationDescription = o.ReviewAndVerficationDescription,
                                                    ReviewAndVerficationDate = o.ReviewAndVerficationDate,
                                                    ReviewAndVerficationSignature = o.ReviewAndVerficationSignature,
                                                    InvestigationDescription = o.InvestigationDescription,
                                                    RCAMethod = o.RCAMethod,
                                                    IsConclusion = o.IsConclusion,
                                                    ConclusionReason = o.ConclusionReason,
                                                    CorrectiveDescription = o.CorrectiveDescription,
                                                    IsProposedRequired = o.IsProposedRequired,
                                                    RCADate = o.RCADate,
                                                    RCASignature = o.RCASignature,
                                                    IsReviewAndApproved = o.IsReviewAndApproved,
                                                    ReviewAndApprovedSignature = o.ReviewAndApprovedSignature,
                                                    CorrectiveActionId = o.CorrectiveActionId,
                                                    CorrectiveActionComments = o.CorrectiveActionComments,
                                                    CorrectiveActionSignature = o.CorrectiveActionSignature,
                                                    CorrectiveActionDate = o.CorrectiveActionDate,
                                                    IsRequired = o.IsRequired,
                                                    IsConcerned = o.IsConcerned,
                                                    IsNotified = o.IsNotified,
                                                    IsEffective = o.IsEffective,
                                                    ActionSignature = o.ActionSignature,
                                                    Id = o.Id,
                                                    Status = o.Status,
                                                    CreationTime = o.CreationTime

                                                },
                                                InternalAuditScheduleAuditPurpose = s2 == null || s2.AuditPurpose == null ? "" : s2.AuditPurpose.ToString(),
                                                OrganizationUnitDisplayName = s3 == null || s3.DisplayName == null ? "" : s3.DisplayName.ToString(),
                                                DocumentManagementDocumentName = s4 == null || s4.DocumentName == null ? "" : s4.DocumentName.ToString(),
                                                OrganizationUnitDisplayName2 = s5 == null || s5.DisplayName == null ? "" : s5.DisplayName.ToString(),
                                                UserName = s6 == null || s6.Name == null ? "" : s6.Name.ToString(),
                                                OrganizationUnitDisplayName3 = s7 == null || s7.DisplayName == null ? "" : s7.DisplayName.ToString(),
                                                UserName2 = s8 == null || s8.Name == null ? "" : s8.Name.ToString(),
                                                UserName3 = s9 == null || s9.Name == null ? "" : s9.Name.ToString(),
                                                UserName4 = s10 == null || s10.Name == null ? "" : s10.Name.ToString(),
                                                UserName5 = s11 == null || s11.Name == null ? "" : s11.Name.ToString(),
                                                UserName6 = s12 == null || s12.Name == null ? "" : s12.Name.ToString(),
                                                UserName7 = s13 == null || s13.Name == null ? "" : s13.Name.ToString(),
                                                UserName8 = s14 == null || s14.Name == null ? "" : s14.Name.ToString(),
                                                UserName9 = s15 == null || s15.Name == null ? "" : s15.Name.ToString(),
                                                UserName10 = s16 == null || s16.Name == null ? "" : s16.Name.ToString(),
                                                UserName11 = s17 == null || s17.Name == null ? "" : s17.Name.ToString(),
                                                UserName12 = s18 == null || s18.Name == null ? "" : s18.Name.ToString(),
                                                UserName13 = s19 == null || s19.Name == null ? "" : s19.Name.ToString(),
                                                UserName14 = s20 == null || s20.Name == null ? "" : s20.Name.ToString(),
                                                OrganizationUnitDisplayName4 = s21 == null || s21.DisplayName == null ? "" : s21.DisplayName.ToString()
                                            };

                    var totalCount = await filteredCorrectiveActions.CountAsync();

                    return new PagedResultDto<GetCorrectiveActionForViewDto>(
                        totalCount,
                        await correctiveActions.ToListAsync()
                    );
                }
            }
          
        }

        public async Task<GetCorrectiveActionForViewDto> GetCorrectiveActionForView(int id)
         {
            var correctiveAction = await _correctiveActionRepository.GetAsync(id);

            var output = new GetCorrectiveActionForViewDto { CorrectiveAction = ObjectMapper.Map<CorrectiveActionDto>(correctiveAction) };

		    if (output.CorrectiveAction.NCSourceId != null)
            {
                var _lookupNCSource = await _lookup_ncSourceRepository.FirstOrDefaultAsync((int)output.CorrectiveAction.NCSourceId);
                output.NCSourceName = _lookupNCSource?.Name?.ToString();
            }

		    if (output.CorrectiveAction.InternalAuditScheduleId != null)
            {
                var _lookupInternalAuditSchedule = await _lookup_internalAuditScheduleRepository.FirstOrDefaultAsync((int)output.CorrectiveAction.InternalAuditScheduleId);
                output.InternalAuditScheduleAuditPurpose = _lookupInternalAuditSchedule?.AutoCode?.ToString();
            }

		    if (output.CorrectiveAction.ProductionOrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ProductionOrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

		    if (output.CorrectiveAction.DocumentManagementId != null)
            {
                var _lookupDocumentManagement = await _lookup_documentManagementRepository.FirstOrDefaultAsync((int)output.CorrectiveAction.DocumentManagementId);
                output.DocumentManagementDocumentName = _lookupDocumentManagement?.DocumentName?.ToString();
            }

		    if (output.CorrectiveAction.EquipmentOrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.EquipmentOrganizationUnitId);
                output.OrganizationUnitDisplayName2 = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

		    if (output.CorrectiveAction.HRUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.HRUserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.CorrectiveAction.NCOrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.NCOrganizationUnitId);
                output.OrganizationUnitDisplayName3 = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

		    if (output.CorrectiveAction.ReassignUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReassignUserId);
                output.UserName2 = _lookupUser?.Name?.ToString();
            }

		    if (output.CorrectiveAction.CorrectionAssignedTo != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectionAssignedTo);
                output.UserName3 = _lookupUser?.Name?.ToString();
            }

		    if (output.CorrectiveAction.CorrectionVerificationUserID != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectionVerificationUserID);
                output.UserName4 = _lookupUser?.Name?.ToString();
            }

		    if (output.CorrectiveAction.InvestigationUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.InvestigationUserId);
                output.UserName5 = _lookupUser?.Name?.ToString();
            }

		    if (output.CorrectiveAction.ReviewAndApproveUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReviewAndApproveUserId);
                output.UserName6 = _lookupUser?.Name?.ToString();
            }

		    if (output.CorrectiveAction.CorrectiveUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectiveUserId);
                output.UserName7 = _lookupUser?.Name?.ToString();
            }

		    if (output.CorrectiveAction.ReviewAndVerificationUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReviewAndVerificationUserId);
                output.UserName8 = _lookupUser?.Name?.ToString();
            }

		    if (output.CorrectiveAction.CorrectionActionTakekById != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectionActionTakekById);
                output.UserName9 = _lookupUser?.Name?.ToString();
            }

		    if (output.CorrectiveAction.ReviewAndVerficationUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReviewAndVerficationUserId);
                output.UserName10 = _lookupUser?.Name?.ToString();
            }

		    if (output.CorrectiveAction.ReviewAndApprovedById != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReviewAndApprovedById);
                output.UserName11 = _lookupUser?.Name?.ToString();
            }

		    if (output.CorrectiveAction.CorrectiveActionById != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectiveActionById);
                output.UserName12 = _lookupUser?.Name?.ToString();
            }

		    if (output.CorrectiveAction.SentbackUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.SentbackUserId);
                output.UserName13 = _lookupUser?.Name?.ToString();
            }

		    if (output.CorrectiveAction.ActionVerfiedUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ActionVerfiedUserId);
                output.UserName14 = _lookupUser?.Name?.ToString();
            }

		    if (output.CorrectiveAction.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.OrganizationUnitId);
                output.OrganizationUnitDisplayName4 = _lookupOrganizationUnit?.DisplayName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_CorrectiveActions_Edit)]
		 public async Task<GetCorrectiveActionForEditOutput> GetCorrectiveActionForEdit(EntityDto input)
         {
          
                var correctiveAction = await _correctiveActionRepository.FirstOrDefaultAsync(input.Id);

                var output = new GetCorrectiveActionForEditOutput { CorrectiveAction = ObjectMapper.Map<CreateOrEditCorrectiveActionDto>(correctiveAction) };

            var data = await UserManager.GetUsersInRoleAsync(StaticRoleNames.Tenants.ManagementRepresentative);
            if (data.Count > 0)
                output.CorrectiveAction.IsMR = true;
            output.MyFiles = await GetFilesInSubfolder("CorrectiveAction/" + correctiveAction.Id);

            if (output.CorrectiveAction.NCSourceId != null)
                {
                    var _lookupNCSource = await _lookup_ncSourceRepository.FirstOrDefaultAsync((int)output.CorrectiveAction.NCSourceId);
                    output.NCSourceName = _lookupNCSource?.Name?.ToString();
                }

                if (output.CorrectiveAction.InternalAuditScheduleId != null)
                {
                    var _lookupInternalAuditSchedule = await _lookup_internalAuditScheduleRepository.FirstOrDefaultAsync((int)output.CorrectiveAction.InternalAuditScheduleId);
                    output.InternalAuditScheduleAuditPurpose = _lookupInternalAuditSchedule?.AutoCode?.ToString();
                }

                if (output.CorrectiveAction.ProductionOrganizationUnitId != null)
                {
                    var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ProductionOrganizationUnitId);
                    output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
                }

                if (output.CorrectiveAction.DocumentManagementId != null)
                {
                    var _lookupDocumentManagement = await _lookup_documentManagementRepository.FirstOrDefaultAsync((int)output.CorrectiveAction.DocumentManagementId);
                    output.DocumentManagementDocumentName = _lookupDocumentManagement?.DocumentName?.ToString();
                }

                if (output.CorrectiveAction.EquipmentOrganizationUnitId != null)
                {
                    var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.EquipmentOrganizationUnitId);
                    output.OrganizationUnitDisplayName2 = _lookupOrganizationUnit?.DisplayName?.ToString();
                }

                if (output.CorrectiveAction.HRUserId != null)
                {
                    var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.HRUserId);
                    output.UserName = _lookupUser?.Name?.ToString();
                }

                if (output.CorrectiveAction.NCOrganizationUnitId != null)
                {
                    var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.NCOrganizationUnitId);
                    output.OrganizationUnitDisplayName3 = _lookupOrganizationUnit?.DisplayName?.ToString();
              if(output.MyFiles.Count==0)
                {
                    output.MyFiles = await GetFilesInSubfolder(output.OrganizationUnitDisplayName3+"/CorrectiveAction/" + correctiveAction.Id);

                }
            }

                if (output.CorrectiveAction.ReassignUserId != null)
                {
                    var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReassignUserId);
                    output.UserName2 = _lookupUser?.Name?.ToString();
                }

                if (output.CorrectiveAction.CorrectionAssignedTo != null)
                {
                    var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectionAssignedTo);
                    output.UserName3 = _lookupUser?.Name?.ToString();
                }

                if (output.CorrectiveAction.CorrectionVerificationUserID != null)
                {
                    var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectionVerificationUserID);
                    output.UserName4 = _lookupUser?.Name?.ToString();
                }

                if (output.CorrectiveAction.InvestigationUserId != null)
                {
                    var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.InvestigationUserId);
                    output.UserName5 = _lookupUser?.Name?.ToString();
                }

                if (output.CorrectiveAction.ReviewAndApproveUserId != null)
                {
                    var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReviewAndApproveUserId);
                    output.UserName6 = _lookupUser?.Name?.ToString();
                }

                if (output.CorrectiveAction.CorrectiveUserId != null)
                {
                    var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectiveUserId);
                    output.UserName7 = _lookupUser?.Name?.ToString();
                }

                if (output.CorrectiveAction.ReviewAndVerificationUserId != null)
                {
                    var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReviewAndVerificationUserId);
                    output.UserName8 = _lookupUser?.Name?.ToString();
                }

                if (output.CorrectiveAction.CorrectionActionTakekById != null)
                {
                    var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectionActionTakekById);
                    output.UserName9 = _lookupUser?.Name?.ToString();
                }

                if (output.CorrectiveAction.ReviewAndVerficationUserId != null)
                {
                    var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReviewAndVerficationUserId);
                    output.UserName10 = _lookupUser?.Name?.ToString();
                }

                if (output.CorrectiveAction.ReviewAndApprovedById != null)
                {
                    var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReviewAndApprovedById);
                    output.UserName11 = _lookupUser?.Name?.ToString();
                }

                if (output.CorrectiveAction.CorrectiveActionById != null)
                {
                    var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectiveActionById);
                    output.UserName12 = _lookupUser?.Name?.ToString();
                }

                if (output.CorrectiveAction.SentbackUserId != null)
                {
                    var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.SentbackUserId);
                    output.UserName13 = _lookupUser?.Name?.ToString();
                }

                if (output.CorrectiveAction.ActionVerfiedUserId != null)
                {
                    var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ActionVerfiedUserId);
                    output.UserName14 = _lookupUser?.Name?.ToString();
                }

                if (output.CorrectiveAction.OrganizationUnitId != null)
                {
                    var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.OrganizationUnitId);
                    output.OrganizationUnitDisplayName4 = _lookupOrganizationUnit?.DisplayName?.ToString();
                }
                //if (output.CorrectiveAction.Status == (int?)Status.ModuleStatusNames.CAR.WaitingForApproval)
                //{
                //    var MR = (from u in _lookup_userRepository.GetAllList()
                //              join ur in _userRoleRepository.GetAllList() on u.Id equals ur.UserId
                //              join r in _roleRepository.GetAllList() on ur.RoleId equals r.Id
                //              where r.Name == "Management Representative"
                //              select u).FirstOrDefault();
                //    if (MR != null)
                //    {
                //        output.CorrectiveAction.MRId = MR.Id;
                //    }
                //}
                return output;
            
          
         }

        [AbpAuthorize(AppPermissions.Pages_CorrectiveActions_Edit)]
        public async Task<GetCorrectiveActionForEditOutput> GetCorrectiveActionForEditRisk(EntityDto input)
        {
          
                var correctiveAction = await _correctiveActionRepository.FirstOrDefaultAsync(c => c.MasterRecordId == input.Id && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Risk);

                var output = new GetCorrectiveActionForEditOutput { CorrectiveAction = ObjectMapper.Map<CreateOrEditCorrectiveActionDto>(correctiveAction) };
                if (correctiveAction != null)
                {
                    if (output.CorrectiveAction.NCSourceId != null)
                    {
                        var _lookupNCSource = await _lookup_ncSourceRepository.FirstOrDefaultAsync((int)output.CorrectiveAction.NCSourceId);
                        output.NCSourceName = _lookupNCSource?.Name?.ToString();
                    }

                    if (output.CorrectiveAction.InternalAuditScheduleId != null)
                    {
                        var _lookupInternalAuditSchedule = await _lookup_internalAuditScheduleRepository.FirstOrDefaultAsync((int)output.CorrectiveAction.InternalAuditScheduleId);
                        output.InternalAuditScheduleAuditPurpose = _lookupInternalAuditSchedule?.AutoCode?.ToString();
                    }

                    if (output.CorrectiveAction.ProductionOrganizationUnitId != null)
                    {
                        var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ProductionOrganizationUnitId);
                        output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
                    }

                    if (output.CorrectiveAction.DocumentManagementId != null)
                    {
                        var _lookupDocumentManagement = await _lookup_documentManagementRepository.FirstOrDefaultAsync((int)output.CorrectiveAction.DocumentManagementId);
                        output.DocumentManagementDocumentName = _lookupDocumentManagement?.DocumentName?.ToString();
                    }

                    if (output.CorrectiveAction.EquipmentOrganizationUnitId != null)
                    {
                        var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.EquipmentOrganizationUnitId);
                        output.OrganizationUnitDisplayName2 = _lookupOrganizationUnit?.DisplayName?.ToString();
                    }

                    if (output.CorrectiveAction.HRUserId != null)
                    {
                        var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.HRUserId);
                        output.UserName = _lookupUser?.Name?.ToString();
                    }

                    if (output.CorrectiveAction.NCOrganizationUnitId != null)
                    {
                        var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.NCOrganizationUnitId);
                        output.OrganizationUnitDisplayName3 = _lookupOrganizationUnit?.DisplayName?.ToString();
                    }

                    if (output.CorrectiveAction.ReassignUserId != null)
                    {
                        var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReassignUserId);
                        output.UserName2 = _lookupUser?.Name?.ToString();
                    }

                    if (output.CorrectiveAction.CorrectionAssignedTo != null)
                    {
                        var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectionAssignedTo);
                        output.UserName3 = _lookupUser?.Name?.ToString();
                    }

                    if (output.CorrectiveAction.CorrectionVerificationUserID != null)
                    {
                        var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectionVerificationUserID);
                        output.UserName4 = _lookupUser?.Name?.ToString();
                    }

                    if (output.CorrectiveAction.InvestigationUserId != null)
                    {
                        var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.InvestigationUserId);
                        output.UserName5 = _lookupUser?.Name?.ToString();
                    }

                    if (output.CorrectiveAction.ReviewAndApproveUserId != null)
                    {
                        var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReviewAndApproveUserId);
                        output.UserName6 = _lookupUser?.Name?.ToString();
                    }

                    if (output.CorrectiveAction.CorrectiveUserId != null)
                    {
                        var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectiveUserId);
                        output.UserName7 = _lookupUser?.Name?.ToString();
                    }

                    if (output.CorrectiveAction.ReviewAndVerificationUserId != null)
                    {
                        var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReviewAndVerificationUserId);
                        output.UserName8 = _lookupUser?.Name?.ToString();
                    }

                    if (output.CorrectiveAction.CorrectionActionTakekById != null)
                    {
                        var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectionActionTakekById);
                        output.UserName9 = _lookupUser?.Name?.ToString();
                    }

                    if (output.CorrectiveAction.ReviewAndVerficationUserId != null)
                    {
                        var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReviewAndVerficationUserId);
                        output.UserName10 = _lookupUser?.Name?.ToString();
                    }

                    if (output.CorrectiveAction.ReviewAndApprovedById != null)
                    {
                        var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReviewAndApprovedById);
                        output.UserName11 = _lookupUser?.Name?.ToString();
                    }

                    if (output.CorrectiveAction.CorrectiveActionById != null)
                    {
                        var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectiveActionById);
                        output.UserName12 = _lookupUser?.Name?.ToString();
                    }

                    if (output.CorrectiveAction.SentbackUserId != null)
                    {
                        var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.SentbackUserId);
                        output.UserName13 = _lookupUser?.Name?.ToString();
                    }

                    if (output.CorrectiveAction.ActionVerfiedUserId != null)
                    {
                        var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ActionVerfiedUserId);
                        output.UserName14 = _lookupUser?.Name?.ToString();
                    }

                    if (output.CorrectiveAction.OrganizationUnitId != null)
                    {
                        var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.OrganizationUnitId);
                        output.OrganizationUnitDisplayName4 = _lookupOrganizationUnit?.DisplayName?.ToString();
                    }
                }
                return output;
            
           
        }



        public async Task<object> CreateOrEdit(CreateOrEditCorrectiveActionDto input)
         {
            int Id = 0;
            if(input.Id == null){
                Id = await Create(input);
			}
			else{
				Id= await Update(input);
			}
            return Id;
         }

		 [AbpAuthorize(AppPermissions.Pages_CorrectiveActions_Create)]
		 protected virtual async Task<int> Create(CreateOrEditCorrectiveActionDto input)
         {
           
                var correctiveAction = ObjectMapper.Map<CorrectiveAction>(input);


                if (AbpSession.TenantId != null)
                {
                    correctiveAction.TenantId = (int?)AbpSession.TenantId;
                }
            var MR = await UserManager.GetUsersInRoleAsync(StaticRoleNames.Tenants.ManagementRepresentative);
                         
                var Id = await _correctiveActionRepository.InsertAndGetIdAsync(correctiveAction);
            if (MR.Count > 0)
            {
                foreach (var itm in MR)
                {
                    //      var user = await UserManager.GetUserByIdAsync(itm.Id);
                    //      var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);
                    //await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "A corrective action has been submitted and assigned to you for review and further assignments", NotificationSeverity.Info);
                    //MailMessage mail = new MailMessage
                    //{
                    //    Subject = "A Corective action is created",
                    //    Body = "Find the following Information",
                    //    IsBodyHtml = true,
                    //    To = { user.EmailAddress },
                    //    From = new MailAddress(usermain.EmailAddress)
                    //};
                      var correctiveActionDto = ObjectMapper.Map<CreateOrEditCorrectiveActionDto>(correctiveAction);
                   // var correctiveActionDto = ObjectMapper.Map<CANotificationDto>(correctiveAction);
                    await BackgroundJobManager.EnqueueAsync<CANotificationJob, CANotificationJobArgs>(new CANotificationJobArgs
                    {
                        TenantId = (int?)AbpSession.TenantId,
                        Corrective= correctiveActionDto,
                        UserId = itm.Id,
                        NotificationType = 4,
                        Status = 0,
                        SenderId = AbpSession.UserId
                    });

                }
                
            }
            else
            {
                var correctiveActionDto1 = ObjectMapper.Map<CreateOrEditCorrectiveActionDto>(correctiveAction);
                await BackgroundJobManager.EnqueueAsync<CANotificationJob, CANotificationJobArgs>(new CANotificationJobArgs
                {
                    TenantId = (int?)AbpSession.TenantId,
                    Corrective = correctiveActionDto1,
                    UserId = AbpSession.UserId.Value,
                    NotificationType = 4,
                    Status = 0,
                    SenderId = AbpSession.UserId
                });
            }


                return Id;
            
          
         }

		 [AbpAuthorize(AppPermissions.Pages_CorrectiveActions_Edit)]
		 protected virtual async Task<int> Update(CreateOrEditCorrectiveActionDto input)
         {
           
                var correctiveAction = await _correctiveActionRepository.FirstOrDefaultAsync((int)input.Id);

                if (input.IsAccepted == 2 && (input.Status == (int?)Status.ModuleStatusNames.CAR.WaitingForApproval || input.Status == (int?)Status.ModuleStatusNames.CAR.Reassigned))
                {
                    if (input.FindingId != null)
                    {
                        var finding = (from af in _auditFindingRepository.GetAll()
                                       where af.Id == input.FindingId
                                       select af).FirstOrDefault();
                        finding.Status = (int?)Status.ModuleStatusNames.Finding.Close;
                        await _auditFindingRepository.UpdateAsync(finding);
                    }
                    if (input.Status == (int?)Status.ModuleStatusNames.CAR.WaitingForApproval)
                    {
                        input.MRId = AbpSession.UserId;
                    }
                    var user = await UserManager.GetUserByIdAsync(correctiveAction.CreatorUserId.Value);
                    var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);

                    //await _userEmailer.(
                  //khubaib1  await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "The corrective action you submitted has been rejected, please login the platform to find more details.", NotificationSeverity.Info);
                    correctiveAction.Status = (int?)Status.ModuleStatusNames.CAR.Rejected;
                //MailMessage mail = new MailMessage
                //{
                //    Subject = "A Corective action is Rejected",
                //    Body = "A Corective action is Rejected",
                //    IsBodyHtml = true,
                //    To = { user.EmailAddress },
                //    From = new MailAddress(usermain.EmailAddress)
                //};
                //await _emailSender.SendAsync(mail);
                await BackgroundJobManager.EnqueueAsync<CANotificationJob, CANotificationJobArgs>(new CANotificationJobArgs
                {
                    TenantId = (int?)AbpSession.TenantId,
                    Corrective = input,
                    UserId = user.Id,
                    NotificationType = 4,
                    Status = (int?)Status.ModuleStatusNames.CAR.Rejected,
                    SenderId = AbpSession.UserId
                });
            }
                else if (input.IsAccepted == 1 && input.Status == (int?)Status.ModuleStatusNames.CAR.WaitingForApproval || input.IsAccepted == 1 && input.Status == (int?)Status.ModuleStatusNames.CAR.Reassigned)
                {
                    if (input.Status == (int?)Status.ModuleStatusNames.CAR.WaitingForApproval)
                    {
                        input.MRSignature = AbpSession.UserId.Value.ToString();
                    }
                    input.Status = (int?)Status.ModuleStatusNames.CAR.ReviewedAndAssigned;
               
                  var user = await UserManager.GetUserByIdAsync(input.CorrectionAssignedTo.Value);
                //khubaib1 var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);
                await BackgroundJobManager.EnqueueAsync<CANotificationJob, CANotificationJobArgs>(new CANotificationJobArgs
                {
                    TenantId = (int?)AbpSession.TenantId,
                    Corrective = input,
                    UserId = user.Id,
                    NotificationType = 4,
                    Status = (int?)Status.ModuleStatusNames.CAR.ReviewedAndAssigned,
                    SenderId = AbpSession.UserId
                });
                // khubaib1       await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "A corrective action has been assigned to you for taking immediate containment/ correction", NotificationSeverity.Info);
                //MailMessage mail = new MailMessage
                //{
                //    Subject = "A Corective action is Assigned",
                //    Body = "A Corective action is Assigned",
                //    IsBodyHtml = true,
                //    To = { user.EmailAddress },
                //    From = new MailAddress(usermain.EmailAddress)
                //};
                //await _emailSender.SendAsync(mail); 

                //////////
                //var user1 = await UserManager.GetUserByIdAsync(input.CorrectionVerificationUserID.Value);
                //await _appNotifier.SendMessageAsync(user1.ToUserIdentifier(), "You have been assigned to review and verify the correction/ containment actions taken on a Corrective Action Request", NotificationSeverity.Info);

                ////MailMessage mail1 = new MailMessage
                ////{
                ////    Subject = "A Corective action is Assigned for verification",
                ////    Body = "A Corective action is Assignedfor verification",
                ////    IsBodyHtml = true,
                ////    To = { user1.EmailAddress },
                ////    From = new MailAddress(usermain.EmailAddress)
                ////};
                ////await _emailSender.SendAsync(mail1);

                //////////
                var user2 = await UserManager.GetUserByIdAsync(input.InvestigationUserId.Value);

                //MailMessage mail2 = new MailMessage
                //{
                //    Subject = "A Corective action is Assigned for Investigation",
                //    Body = "A Corective action is Assignedfor Investigation",
                //    IsBodyHtml = true,
                //    To = { user2.EmailAddress },
                //    From = new MailAddress(usermain.EmailAddress)
                //};
                //await _emailSender.SendAsync(mail2);

                //khubaib1     await _appNotifier.SendMessageAsync(user2.ToUserIdentifier(), "A corrective action request has been assigned to you for analysis and corrective action proposal", NotificationSeverity.Info);
                await BackgroundJobManager.EnqueueAsync<CANotificationJob, CANotificationJobArgs>(new CANotificationJobArgs
                {
                    TenantId = (int?)AbpSession.TenantId,
                    Corrective = input,
                    UserId = user2.Id,
                    NotificationType = 4,
                    Status = (int?)Status.ModuleStatusNames.CAR.ReviewedAndAssigned,
                    SenderId = AbpSession.UserId
                });
                /////////////////////////

                //var user3 = await UserManager.GetUserByIdAsync(input.ReviewAndApproveUserId.Value);
                ////MailMessage mail3 = new MailMessage
                ////{
                ////    Subject = "A Corective action is Assigned for Review",
                ////    Body = "A Corective action is Assigned for Review",
                ////    IsBodyHtml = true,
                ////    To = { user3.EmailAddress },
                ////    From = new MailAddress(usermain.EmailAddress)
                ////};
                ////await _emailSender.SendAsync(mail3);
                //await _appNotifier.SendMessageAsync(user3.ToUserIdentifier(), "You have been assigned to review and approve the identified root cause and proposed corrective action(s)", NotificationSeverity.Info);
                /////////////////////

                //var user4 = await UserManager.GetUserByIdAsync(input.CorrectiveUserId.Value);
                ////MailMessage mail4 = new MailMessage
                ////{
                ////    Subject = "A Corective action is Assigned for Corrective Action",
                ////    Body = "A Corective action is Assigned for Corrective Action",
                ////    IsBodyHtml = true,
                ////    To = { user4.EmailAddress },
                ////    From = new MailAddress(usermain.EmailAddress)
                ////};
                ////await _emailSender.SendAsync(mail4); 
                //await _appNotifier.SendMessageAsync(user4.ToUserIdentifier(), "A corrective action has been assigned to you for implementation", NotificationSeverity.Info);
                ////////////////////////////////
                //var user5 = await UserManager.GetUserByIdAsync(input.ReviewAndVerificationUserId.Value);
                ////MailMessage mail5 = new MailMessage
                ////{
                ////    Subject = "A Corective action is Assigned for Verification",
                ////    Body = "A Corective action is Assigned for Corrective Verification",
                ////    IsBodyHtml = true,
                ////    To = { user4.EmailAddress },
                ////    From = new MailAddress(usermain.EmailAddress)
                ////};
                ////await _emailSender.SendAsync(mail5);
                //await _appNotifier.SendMessageAsync(user5.ToUserIdentifier(), "A corrective action has been assigned to you for final review and verification of effectiveness", NotificationSeverity.Info);


            }
                else if (input.IsAccepted == 3 && input.Status == (int?)Status.ModuleStatusNames.CAR.WaitingForApproval)
                {
                    if (input.Status == (int?)Status.ModuleStatusNames.CAR.WaitingForApproval)
                    {
                        input.MRSignature = AbpSession.UserId.Value.ToString();
                    }
                    input.Status = (int?)Status.ModuleStatusNames.CAR.Reassigned;

                    // Track reassignment history in JSON format
                    var reassignmentEntry = new
                    {
                        UserId = input.ReassignUserId.Value,
                        DateTime = DateTime.Now,
                        Reason = !string.IsNullOrEmpty(input.IsAcceptedReason) ? input.IsAcceptedReason : "Reassigned for further action",
                        ReassignedBy = AbpSession.UserId.Value
                    };

                    // Parse existing history or create new list
                    List<object> reassignmentHistory = new List<object>();
                    if (!string.IsNullOrEmpty(input.ReassignmentHistory))
                    {
                        try
                        {
                            reassignmentHistory = JsonConvert.DeserializeObject<List<object>>(input.ReassignmentHistory) ?? new List<object>();
                        }
                        catch (JsonException)
                        {
                            // If JSON is invalid, start fresh
                            reassignmentHistory = new List<object>();
                        }
                    }

                    // Add new entry to history
                    reassignmentHistory.Add(reassignmentEntry);

                    // Save updated history back to entity
                    input.ReassignmentHistory = JsonConvert.SerializeObject(reassignmentHistory, Formatting.Indented);

                    var user = await UserManager.GetUserByIdAsync(input.ReassignUserId.Value);
                // await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "You have been assigned the role of administrator for a corrective action", NotificationSeverity.Info);
                await _appNotifier.SendMessageAsync(
                        user.ToUserIdentifier(),
                        new LocalizableString("Youhavebeenassignedtheroleofadministratorforacorrectiveaction", GRCConsts.LocalizationSourceName),
                        null,
                        Abp.Notifications.NotificationSeverity.Success);

                await BackgroundJobManager.EnqueueAsync<CANotificationJob, CANotificationJobArgs>(new CANotificationJobArgs
                {
                    TenantId = (int?)AbpSession.TenantId,
                    Corrective = input,
                    UserId = user.Id,
                    NotificationType = 4,
                    Status = (int?)Status.ModuleStatusNames.CAR.Reassigned,
                    SenderId = AbpSession.UserId
                });
                //  var MR = await UserManager.GetUsersInRoleAsync(StaticRoleNames.Tenants.ManagementRepresentative);

                //if (MR.Count > 0)
                //{
                //    foreach (var itm in MR)
                //    {
                //        var user1 = await UserManager.GetUserByIdAsync(itm.Id);
                //        var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);
                //        MailMessage mail = new MailMessage
                //        {
                //            Subject = "A Corective action is created",
                //            Body = "Find the following Information",
                //            IsBodyHtml = true,
                //            To = { user.EmailAddress },
                //            From = new MailAddress(usermain.EmailAddress)
                //        };

                //    }

                //}
            }
            //else if (input.IsAccepted == 1 && input.Status == (int?)Status.ModuleStatusNames.CAR.ReviewedAndAssigned)
            //{
            //       var userIds = new List<long?>
            //       {
            //        input.CorrectionAssignedTo,
            //        input.CorrectionVerificationUserID,
            //        input.InvestigationUserId,
            //        input.ReviewAndApproveUserId,
            //        input.CorrectiveUserId,
            //        input.ReviewAndVerficationUserId
            //       }.Where(id => id.HasValue).Select(id => id.Value).ToList();
            //    // Process each user sequentially
            //    foreach (var userId in userIds)
            //    {
            //        var user = await UserManager.GetUserByIdAsync(userId);

            //        // Enqueue background job for each user
            //        await BackgroundJobManager.EnqueueAsync<CANotificationJob, CANotificationJobArgs>(new CANotificationJobArgs
            //        {
            //            TenantId = (int?)AbpSession.TenantId,
            //            Corrective = input,
            //            UserId = user.Id,
            //            NotificationType = 4,
            //            Status = (int?)Status.ModuleStatusNames.CAR.ReviewedAndAssigned,
            //            SenderId = AbpSession.UserId
            //        });
            //    }
                // await BackgroundJobManager.EnqueueAsync<CANotificationJob, CANotificationJobArgs>(new CANotificationJobArgs
                //{
                //    TenantId = (int?)AbpSession.TenantId,
                //    Corrective = input,
                //    UserId = user.Id,
                //    NotificationType = 4,
                //    Status = (int?)Status.ModuleStatusNames.CAR.Reassigned,
                //    SenderId = AbpSession.UserId
                //});

          //  }
            else if (input.Status == (int?)Status.ModuleStatusNames.CAR.ReviewedAndAssigned )
                {
                    input.Status = (int?)Status.ModuleStatusNames.CAR.Containment;
                    // input.CorrectionActionTakekBy = string.Join(",", input.CorrectionActionTakekByList);
                    input.CorrectionActionTakekByLastModifiedTime = DateTime.Now;
                    input.CorrectionActionTakekById = AbpSession.UserId;
                    var user = await UserManager.GetUserByIdAsync(input.CorrectionVerificationUserID.Value);
                    var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);
                    input.CorrectionVerificationDueDate = (input.CorrectionVerificationFrequency == 1 ? input.CorrectionActionTakekByLastModifiedTime.Value.AddDays(input.CorrectionVerificationDuration.Value) : input.CorrectionVerificationFrequency == 2 ? input.CorrectionActionTakekByLastModifiedTime.Value.AddDays(7 * input.CorrectionVerificationDuration.Value) : input.CorrectionActionTakekByLastModifiedTime.Value.AddMonths(input.CorrectionVerificationDuration.Value));
                //khubaib1    await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "You have been assigned to review and verify the correction/ containment actions taken on a Corrective Action Request", NotificationSeverity.Info);
                //MailMessage mail = new MailMessage
                //{
                //    Subject = "A Corective action is Assigned for containment verification",
                //    Body = "A Corective action is Assigned for containment verification",
                //    IsBodyHtml = true,
                //    To = { user.EmailAddress },
                //    From = new MailAddress(usermain.EmailAddress)
                //};
                //await _emailSender.SendAsync(mail);
                await BackgroundJobManager.EnqueueAsync<CANotificationJob, CANotificationJobArgs>(new CANotificationJobArgs
                {
                    TenantId = (int?)AbpSession.TenantId,
                    Corrective = input,
                    UserId = user.Id,
                    NotificationType = 4,
                    Status = (int?)Status.ModuleStatusNames.CAR.Containment,
                    SenderId = AbpSession.UserId
                });

                // Notification to Management Representative (MR)
                if (!string.IsNullOrEmpty(input.MRSignature))
                {
                    var mrUserId = long.Parse(input.MRSignature);
                    await BackgroundJobManager.EnqueueAsync<CANotificationJob, CANotificationJobArgs>(new CANotificationJobArgs
                    {
                        TenantId = (int?)AbpSession.TenantId,
                        Corrective = input,
                        UserId = mrUserId,
                        NotificationType = 4,
                        Status = (int?)Status.ModuleStatusNames.CAR.Containment,
                        SenderId = AbpSession.UserId
                    });
                }

                // Notification to Review and Verification user
                if (input.CorrectionVerificationUserID.HasValue)
                {
                    await BackgroundJobManager.EnqueueAsync<CANotificationJob, CANotificationJobArgs>(new CANotificationJobArgs
                    {
                        TenantId = (int?)AbpSession.TenantId,
                        Corrective = input,
                        UserId = input.CorrectionVerificationUserID.Value,
                        NotificationType = 4,
                        Status = (int?)Status.ModuleStatusNames.CAR.Containment,
                        SenderId = AbpSession.UserId
                    });
                }
            }
                else if (input.Status == (int?)Status.ModuleStatusNames.CAR.Containment && input.ReviewAndVerficationUsers != null)
                {
                    // Add containment verification decision to JSON history
                    var verificationEntry = new {
                        UserId = AbpSession.UserId,
                        DateTime = DateTime.Now,
                        Decision = input.ReviewAndVerificationStatus == 1 ? "Yes" : "No",
                        DecisionValue = input.ReviewAndVerificationStatus,
                        VerifiedBy = AbpSession.UserId
                    };
                    
                    List<object> verificationHistory = new List<object>();
                    if (!string.IsNullOrEmpty(input.ContainmentVerificationHistory))
                    {
                        verificationHistory = JsonConvert.DeserializeObject<List<object>>(input.ContainmentVerificationHistory);
                    }
                    verificationHistory.Add(verificationEntry);
                    input.ContainmentVerificationHistory = JsonConvert.SerializeObject(verificationHistory);
                    
                    if (input.ReviewAndVerificationStatus == 2)
                    {
                        input.Status = (int?)Status.ModuleStatusNames.CAR.ReviewedAndAssigned;

                    }
                    else
                    {
                        input.Status = (int?)Status.ModuleStatusNames.CAR.ContainmentVerification;

                    }
                    //   input.ReviewAndVerficationUsers = string.Join(",", input.ReviewAndVerficationUsersList);
                    input.ReviewAndVerficationLastModifiedDate = DateTime.Now;
                    input.ReviewAndVerficationUserId = AbpSession.UserId;
                    
                    // Send notification to containment user about the decision
                    if (input.CorrectionAssignedTo.HasValue)
                    {
                        await BackgroundJobManager.EnqueueAsync<CANotificationJob, CANotificationJobArgs>(new CANotificationJobArgs
                        {
                            TenantId = (int?)AbpSession.TenantId,
                            Corrective = input,
                            UserId = input.CorrectionAssignedTo.Value,
                            NotificationType = 4,
                            Status = input.ReviewAndVerificationStatus == 1 ? (int?)Status.ModuleStatusNames.CAR.ContainmentVerification : (int?)Status.ModuleStatusNames.CAR.ReviewedAndAssigned,
                            SenderId = AbpSession.UserId
                        });
                    }
                  
                //MailMessage mail = new MailMessage
                //{
                //    Subject = "A Corective action is Assigned for Investigation",
                //    Body = "A Corective action is Assigned for Investigation",
                //    IsBodyHtml = true,
                //    To = { user.EmailAddress },
                //    From = new MailAddress(usermain.EmailAddress)
                //};
                //await _emailSender.SendAsync(mail);
            }
            else if (input.Status == (int?)Status.ModuleStatusNames.CAR.ContainmentVerification && input.InvestigationUserId != null)
                {
                    input.Status = (int?)Status.ModuleStatusNames.CAR.Investigation;
                    input.RCALastModifeidDate = DateTime.Now;
                    input.RCAUser = AbpSession.UserId;
                    var user = await UserManager.GetUserByIdAsync(input.ReviewAndVerficationUserId.Value);
                    var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);
                input.ReviewAndApproveDate = (input.ReviewApprovalFrequency == 1 ? input.RCALastModifeidDate.Value.AddDays(input.ReviewApprovalDuration.Value) : input.CorrectiveFrequency == 2 ? input.RCALastModifeidDate.Value.AddDays(7 * input.ReviewApprovalDuration.Value) : input.RCALastModifeidDate.Value.AddMonths(input.ReviewApprovalDuration.Value));

                //khubaib1     await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "A corrective action request has been assigned to you for analysis and corrective action proposal", NotificationSeverity.Info);

                //MailMessage mail = new MailMessage
                //{
                //    Subject = "A Corective action is Assigned for Review",
                //    Body = "A Corective action is Assigned for Review",
                //    IsBodyHtml = true,
                //    To = { user.EmailAddress },
                //    From = new MailAddress(usermain.EmailAddress)
                //};
                //await _emailSender.SendAsync(mail);
                await BackgroundJobManager.EnqueueAsync<CANotificationJob, CANotificationJobArgs>(new CANotificationJobArgs
                {
                    TenantId = (int?)AbpSession.TenantId,
                    Corrective = input,
                    UserId = user.Id,
                    NotificationType = 4,
                    Status = (int?)Status.ModuleStatusNames.CAR.Investigation,
                    SenderId = AbpSession.UserId
                });
            }
            else if (input.Status == (int?)Status.ModuleStatusNames.CAR.Investigation && input.ReviewAndApproveUserId != null)
                {
                    input.Status = (int?)Status.ModuleStatusNames.CAR.ApprovalOfProposedAction;
                    input.ReviewAndApprovedLastModifiedTime = DateTime.Now;
                    input.ReviewAndApprovedById = AbpSession.UserId;
                    var user = await UserManager.GetUserByIdAsync(input.ReviewAndApproveUserId.Value);
                    var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);
                input.CorrectiveDate = (input.CorrectiveFrequency == 1 ? input.ReviewAndApprovedLastModifiedTime.Value.AddDays(input.CorrectiveDuration.Value) : input.CorrectiveFrequency == 2 ? input.ReviewAndApprovedLastModifiedTime.Value.AddDays(7 * input.CorrectiveDuration.Value) : input.ReviewAndApprovedLastModifiedTime.Value.AddMonths(input.CorrectiveDuration.Value));

                //khubaib1     await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "You have been assigned to review and approve the identified root cause and proposed corrective action(s)", NotificationSeverity.Info);
                //MailMessage mail = new MailMessage
                //{
                //    Subject = "A Corective action is Assigned for Corrective Action",
                //    Body = "A Corective action is Assigned for Corrective Action",
                //    IsBodyHtml = true,
                //    To = { user.EmailAddress },
                //    From = new MailAddress(usermain.EmailAddress)
                //};
                //await _emailSender.SendAsync(mail);
                // Send notification to Review and Approval user when investigation requires corrective action
                if (input.IsProposedRequired == 1)
                {
                    await BackgroundJobManager.EnqueueAsync<CANotificationJob, CANotificationJobArgs>(new CANotificationJobArgs
                    {
                        TenantId = (int?)AbpSession.TenantId,
                        Corrective = input,
                        UserId = user.Id,
                        NotificationType = 4,
                        Status = (int?)Status.ModuleStatusNames.CAR.ApprovalOfProposedAction,
                        SenderId = AbpSession.UserId
                    });
                }
            }
            else if (input.Status == (int?)Status.ModuleStatusNames.CAR.ProposedCorrectiveAction && input.StaffSelection != null)
            {
                input.Status = (int?)Status.ModuleStatusNames.CAR.ApprovalOfProposedAction;

                input.ReviewAndApprovedLastModifiedTime = DateTime.Now;
                input.ReviewAndApprovedById = AbpSession.UserId;
                var user = await UserManager.GetUserByIdAsync(input.ReviewAndApproveUserId.Value);
                var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);

                input.CorrectiveDate = (input.CorrectiveFrequency == 1 ? input.ReviewAndApprovedLastModifiedTime.Value.AddDays(input.CorrectiveDuration.Value) : input.CorrectiveFrequency == 2 ? input.ReviewAndApprovedLastModifiedTime.Value.AddDays(7 * input.CorrectiveDuration.Value) : input.ReviewAndApprovedLastModifiedTime.Value.AddMonths(input.CorrectiveDuration.Value));

                // khubaib1     await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "A Corective action is Assigned for Approval of Corrective Action", NotificationSeverity.Info);
                //MailMessage mail = new MailMessage
                //{
                //    Subject = "A Corective action is Assigned for Approval of Corrective Action",
                //    Body = "A Corective action is Assigned for Approval of Corrective Action",
                //    IsBodyHtml = true,
                //    To = { user.EmailAddress },
                //    From = new MailAddress(usermain.EmailAddress)
                //};
                //await _emailSender.SendAsync(mail);
                await BackgroundJobManager.EnqueueAsync<CANotificationJob, CANotificationJobArgs>(new CANotificationJobArgs
                {
                    TenantId = (int?)AbpSession.TenantId,
                    Corrective = input,
                    UserId = user.Id,
                    NotificationType = 4,
                    Status = (int?)Status.ModuleStatusNames.CAR.ProposedCorrectiveAction,
                    SenderId = AbpSession.UserId
                });
            }

            else if (input.Status == (int?)Status.ModuleStatusNames.CAR.ApprovalOfProposedAction && input.ReviewAndApproveStatus != null)
            {
                // Add approval decision to JSON history
                var approvalEntry = new {
                    UserId = AbpSession.UserId,
                    DateTime = DateTime.Now,
                    Decision = input.ReviewAndApproveStatus == 1 ? "Yes" : "No",
                    DecisionValue = input.ReviewAndApproveStatus,
                    ApprovedBy = AbpSession.UserId
                };
                
                List<object> approvalHistory = new List<object>();
                if (!string.IsNullOrEmpty(input.ProposedActionApprovalHistory))
                {
                    approvalHistory = JsonConvert.DeserializeObject<List<object>>(input.ProposedActionApprovalHistory);
                }
                approvalHistory.Add(approvalEntry);
                input.ProposedActionApprovalHistory = JsonConvert.SerializeObject(approvalHistory);
                
                // If approved, proceed to implementation
                if (input.ReviewAndApproveStatus == 1 && input.CorrectiveUserId != null)
                {
                    input.Status = (int?)Status.ModuleStatusNames.CAR.CorrectiveActionImplementation;
                    input.ImplementationModifiedDate = DateTime.Now;
                    input.CorrectiveActionImplementedBy = AbpSession.UserId;
                    var user = await UserManager.GetUserByIdAsync(input.CorrectiveUserId.Value);
                    input.ReviewAndVerificationDate = (input.ReviewVerificationFrequency == 1 ? input.ImplementationModifiedDate.Value.AddDays(input.ReviewVerificationDuration.Value) : input.ReviewVerificationFrequency == 2 ? input.ImplementationModifiedDate.Value.AddDays(7 * input.ReviewVerificationDuration.Value) : input.ImplementationModifiedDate.Value.AddMonths(input.ReviewVerificationDuration.Value));

                    // Send notification to implementor
                    await BackgroundJobManager.EnqueueAsync<CANotificationJob, CANotificationJobArgs>(new CANotificationJobArgs
                    {
                        TenantId = (int?)AbpSession.TenantId,
                        Corrective = input,
                        UserId = user.Id,
                        NotificationType = 4,
                        Status = (int?)Status.ModuleStatusNames.CAR.CorrectiveActionImplementation,
                        SenderId = AbpSession.UserId
                    });
                }
                // If not approved, handle rejection logic here if needed
            }
            else if (input.Status == (int?)Status.ModuleStatusNames.CAR.ApprovalOfProposedAction && input.CorrectiveUserId != null)
                {
                    input.Status = (int?)Status.ModuleStatusNames.CAR.CorrectiveActionImplementation;
                    input.ImplementationModifiedDate = DateTime.Now;
                    input.CorrectiveActionImplementedBy = AbpSession.UserId;
                    var user = await UserManager.GetUserByIdAsync(input.CorrectiveUserId.Value);
                    var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);
                input.ReviewAndVerificationDate = (input.ReviewVerificationFrequency == 1 ? input.ImplementationModifiedDate.Value.AddDays(input.ReviewVerificationDuration.Value) : input.ReviewVerificationFrequency == 2 ? input.ImplementationModifiedDate.Value.AddDays(7 * input.ReviewVerificationDuration.Value) : input.ImplementationModifiedDate.Value.AddMonths(input.ReviewVerificationDuration.Value));

                //khubaib1     await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "A Corective action is Assigned for Corrective Action", NotificationSeverity.Info);
                //MailMessage mail = new MailMessage
                //{
                //    Subject = "A Corective action is Assigned for Corrective Action",
                //    Body = "A Corective action is Assigned for Corrective Action",
                //    IsBodyHtml = true,
                //    To = { user.EmailAddress },
                //    From = new MailAddress(usermain.EmailAddress)
                //};
                //await _emailSender.SendAsync(mail);
                await BackgroundJobManager.EnqueueAsync<CANotificationJob, CANotificationJobArgs>(new CANotificationJobArgs
                {
                    TenantId = (int?)AbpSession.TenantId,
                    Corrective = input,
                    UserId = user.Id,
                    NotificationType = 4,
                    Status = (int?)Status.ModuleStatusNames.CAR.CorrectiveActionImplementation,
                    SenderId = AbpSession.UserId
                });
            }
                else if (input.Status == (int?)Status.ModuleStatusNames.CAR.CorrectiveActionImplementation && input.ReviewAndVerificationUserId != null)
                {
                    // Check if this is the implementation submission (when IsEffective is null/not set yet)
                    if (input.IsEffective == null && input.ReviewAndVerificationUserId != null)
                    {
                        // Send notification to Review and Verification user when implementation is submitted
                        var reviewUser = await UserManager.GetUserByIdAsync(input.ReviewAndVerificationUserId.Value);
                        await BackgroundJobManager.EnqueueAsync<CANotificationJob, CANotificationJobArgs>(new CANotificationJobArgs
                        {
                            TenantId = (int?)AbpSession.TenantId,
                            Corrective = input,
                            UserId = reviewUser.Id,
                            NotificationType = 4,
                            Status = (int?)Status.ModuleStatusNames.CAR.Verification,
                            SenderId = AbpSession.UserId
                        });
                        
                        // Change status to Verification
                        input.Status = (int?)Status.ModuleStatusNames.CAR.Verification;
                    }
                    else if (input.IsEffective == 1)
                    {
                        var user = await UserManager.GetUserByIdAsync(input.CreatorUserId.Value);
                        var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);
                        input.Status = (int?)Status.ModuleStatusNames.CAR.Closed;
                      //  await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "A Corective action is Closed", NotificationSeverity.Info);
                    await _appNotifier.SendMessageAsync(
                    user.ToUserIdentifier(),
                    new LocalizableString("CorrectiveActionClosed", GRCConsts.LocalizationSourceName),
                    null,
                    Abp.Notifications.NotificationSeverity.Success);


                    //MailMessage mail = new MailMessage
                    //{
                    //    Subject = "A Corective action is Closed",
                    //    Body = "A Corective action is Closed",
                    //    IsBodyHtml = true,
                    //    To = { user.EmailAddress },
                    //    From = new MailAddress(usermain.EmailAddress)
                    //};
                    //await _emailSender.SendAsync(mail);
                }
                    else
                    {

                        var user = await UserManager.GetUserByIdAsync(input.CorrectiveActionImplementedBy.Value);
                        var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);
                        input.Status = (int?)Status.ModuleStatusNames.CAR.CorrectiveActionImplementation;
                   //   await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "A Corective action is Not Effective", NotificationSeverity.Info);
                    await _appNotifier.SendMessageAsync(
                 user.ToUserIdentifier(),
                 new LocalizableString("CorrectiveActionNotEffective", GRCConsts.LocalizationSourceName),
                 null,
                 Abp.Notifications.NotificationSeverity.Success);
                    //MailMessage mail = new MailMessage
                    //{
                    //    Subject = "A Corective action is Not Effective",
                    //    Body = "A Corective action is Not Effective",
                    //    IsBodyHtml = true,
                    //    To = { user.EmailAddress },
                    //    From = new MailAddress(usermain.EmailAddress)
                    //};
                    //await _emailSender.SendAsync(mail);
                }
                    input.ActionVerfiedLastModifiedDate = DateTime.Now;
                    input.ActionVerfiedUserId = AbpSession.UserId;

            }

            correctiveAction.CorrectionActionTakekBy = input.CorrectionActionTakekBy;
                correctiveAction.ReviewAndVerficationUsers = input.ReviewAndVerficationUsers;
                correctiveAction.ChangesCommunicated = input.ChangesCommunicated;
                correctiveAction.RCAUsers = input.RCAUsers;
                correctiveAction.CorrectiveActionImplementedUsers = input.CorrectiveActionImplementedUsers;
                correctiveAction.ActionVerfiedUsers = input.ActionVerfiedUsers;
                correctiveAction.ReviewAndApprovedBy = input.ReviewAndApprovedBy;
           
            ObjectMapper.Map(input, correctiveAction);
                return (int)input.Id;
            
         
         }
        public bool IsMR()
        {
            var Reviewer = Task.Run(async () => await UserManager.GetUsersInRoleAsync(StaticRoleNames.Tenants.ManagementRepresentative)).Result;
            if (Reviewer == null)
                return false;
            else
                return Reviewer.Any(user => user.Id == AbpSession.UserId);


        }
        public async Task<string> UploadDocument(IFormFile files, string documentFolder)
        {
            var URL = "";

            //https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
            // Connect to Azure
            var container = await _blobMethods.SetUpContainer();

            if (files.Length > 0)
            {
                //process file
                using (var ms = new MemoryStream())
                {
                    var FileName = files.FileName;
                    //take out the timestamp
                    //  var Timestamp = FindTextBetween(FileName, "[", "]");
                    //   FileName = FileName.Replace("[" + Timestamp + "]", "");

                    var FileNameWithoutExtension = Path.GetFileNameWithoutExtension(FileName);
                    var Extension = Path.GetExtension(FileName);
                    //put the timestamp back in
                    //   FileName = documentFolder + "/" + FileNameWithoutExtension + "[" + GetTimestamp() + "]" + Extension;

                    FileName = documentFolder + "/" + FileNameWithoutExtension + Extension;

                    var DisplayString = L("DocumentUploadedBy", UserManager.GetUserById((long)AbpSession.UserId).FullName, Clock.Now.ToLocalTime().ToString("ddd d MMM yyyy H:mm"));
                    var MediaType = files.ContentType;

                    files.CopyTo(ms);
                    var fileBytes = ms.ToArray();

                    // post to BlobStorage
                    var metaData = new Dictionary<string, string>();
                    metaData.Add("MediaType", MediaType);
                    metaData.Add("TenantId", AbpSession.TenantId.ToString());
                    metaData.Add("UserId", AbpSession.UserId.ToString());
                    metaData.Add("DisplayString", DisplayString);
                    metaData.Add("DocumentFolder", documentFolder);

                    var blob = await _blobMethods.UploadFromByteArray(fileBytes, FileName, MediaType, metaData, "no-cache");

                    // Get a reference to a blob  
                    CloudBlockBlob blockBlob = container.GetBlockBlobReference(files.FileName);
                    URL = blob.Uri.ToString();
                }
            }
            return URL;
        }

        public async Task<List<IncidentFileDto>> GetFilesInSubfolder(string directoryName)
        {

            //https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
            // Connect to Azure
            var container = await _blobMethods.SetUpContainer();

            var blobs = await _blobMethods.GetFilesInSubfolder(directoryName);
            var model = new List<IncidentFileDto>();

            foreach (IListBlobItem blobItem in blobs)
            {
                CloudBlockBlob blob = (CloudBlockBlob)blobItem;
                await blob.FetchAttributesAsync();
                var obj = new IncidentFileDto();

                obj.URL = blob.Uri.ToString();
                obj.FileName = Path.GetFileNameWithoutExtension(blob.Name);
                obj.FileExtension = Path.GetExtension(blob.Name);
                model.Add(obj);

            }

            return model;
        }
        public async Task Delete(EntityDto input)
        {
           
                await _correctiveActionRepository.DeleteAsync(input.Id);

        }
         public async Task UpdateFive(CreateOrEditCorrectiveActionDto input)
         {
          
                var correctiveAction = await _correctiveActionRepository.FirstOrDefaultAsync((int)input.Id);
                correctiveAction.FiveId = input.FiveId;
                correctiveAction.RCAMethod = input.RCAMethod;
                await _correctiveActionRepository.UpdateAsync(correctiveAction);
            
           
         } 

		public async Task<FileDto> GetCorrectiveActionsToExcel(GetAllCorrectiveActionsForExcelInput input)
         {
			
			var filteredCorrectiveActions = _correctiveActionRepository.GetAll()
						.Include( e => e.InternalAuditScheduleFk)
						.Include( e => e.ProductionOrganizationUnitFk)
						.Include( e => e.DocumentManagementFk)
						.Include( e => e.EquipmentOrganizationUnitFk)
						.Include( e => e.HRUserFk)
						.Include( e => e.NCOrganizationUnitFk)
						.Include( e => e.ReassignUserFk)
						.Include( e => e.CorrectionAssignedToFk)
						.Include( e => e.CorrectionVerificationUserFk)
						.Include( e => e.InvestigationUserFk)
						.Include( e => e.ReviewAndApproveUserFk)
						.Include( e => e.CorrectiveUserFk)
						.Include( e => e.ReviewAndVerificationUserFk)
						.Include( e => e.CorrectionActionTakekByFk)
						.Include( e => e.ReviewAndVerficationUserFk)
						.Include( e => e.ReviewAndApprovedByFk)
						.Include( e => e.CorrectiveActionByFk)
						.Include( e => e.SentbackUserFk)
						.Include( e => e.ActionVerfiedUserFk)
						.Include( e => e.OrganizationUnitFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.CustomerName.Contains(input.Filter) || e.CustomerRepresentative.Contains(input.Filter) || e.CustomerContact.Contains(input.Filter) || e.CustomerEmail.Contains(input.Filter) || e.ProcessDescription.Contains(input.Filter) || e.ProcessLocation.Contains(input.Filter) || e.ProductDescription.Contains(input.Filter) || e.BatchNo.Contains(input.Filter) || e.DesignDescription.Contains(input.Filter) || e.DesignFileNo.Contains(input.Filter) || e.CurrentVersion.Contains(input.Filter) || e.ServiceDescription.Contains(input.Filter) || e.ServiceLocation.Contains(input.Filter) || e.ServiceCustomer.Contains(input.Filter) || e.FieldStaff.Contains(input.Filter) || e.LegalIssue.Contains(input.Filter) || e.ExternalAuthority.Contains(input.Filter) || e.Jurisdiction.Contains(input.Filter) || e.CaseId.Contains(input.Filter) || e.SupplierName.Contains(input.Filter) || e.SupplierContact.Contains(input.Filter) || e.SupplierLocation.Contains(input.Filter) || e.POId.Contains(input.Filter) || e.EquipmentName.Contains(input.Filter) || e.EquipmentId.Contains(input.Filter) || e.EquipmentLocation.Contains(input.Filter) || e.SupplierEmail.Contains(input.Filter) || e.NCSubject.Contains(input.Filter) || e.NCDescription.Contains(input.Filter) || e.NCSignature.Contains(input.Filter) || e.IsAcceptedReason.Contains(input.Filter) || e.MRSignature.Contains(input.Filter) || e.CorrectionDescription.Contains(input.Filter) || e.CorrectionSingature.Contains(input.Filter) || e.ReviewAndVerficationDescription.Contains(input.Filter) || e.ReviewAndVerficationSignature.Contains(input.Filter) || e.InvestigationDescription.Contains(input.Filter) || e.ConclusionReason.Contains(input.Filter) || e.CorrectiveDescription.Contains(input.Filter) || e.RCASignature.Contains(input.Filter) || e.ReviewAndApprovedSignature.Contains(input.Filter) || e.CorrectiveActionComments.Contains(input.Filter) || e.CorrectiveActionSignature.Contains(input.Filter) || e.ActionSignature.Contains(input.Filter))
						.WhereIf(input.MinNCCategoryIdFilter != null, e => e.NCCategoryId >= input.MinNCCategoryIdFilter)
						.WhereIf(input.MaxNCCategoryIdFilter != null, e => e.NCCategoryId <= input.MaxNCCategoryIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CustomerNameFilter),  e => e.CustomerName == input.CustomerNameFilter)
						.WhereIf(input.MinCustomerIdFilter != null, e => e.CustomerId >= input.MinCustomerIdFilter)
						.WhereIf(input.MaxCustomerIdFilter != null, e => e.CustomerId <= input.MaxCustomerIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CustomerRepresentativeFilter),  e => e.CustomerRepresentative == input.CustomerRepresentativeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CustomerContactFilter),  e => e.CustomerContact == input.CustomerContactFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CustomerEmailFilter),  e => e.CustomerEmail == input.CustomerEmailFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProcessDescriptionFilter),  e => e.ProcessDescription == input.ProcessDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProcessLocationFilter),  e => e.ProcessLocation == input.ProcessLocationFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProductDescriptionFilter),  e => e.ProductDescription == input.ProductDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.BatchNoFilter),  e => e.BatchNo == input.BatchNoFilter)
						.WhereIf(input.MinProductionDateFilter != null, e => e.ProductionDate >= input.MinProductionDateFilter)
						.WhereIf(input.MaxProductionDateFilter != null, e => e.ProductionDate <= input.MaxProductionDateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DesignDescriptionFilter),  e => e.DesignDescription == input.DesignDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DesignFileNoFilter),  e => e.DesignFileNo == input.DesignFileNoFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CurrentVersionFilter),  e => e.CurrentVersion == input.CurrentVersionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ServiceDescriptionFilter),  e => e.ServiceDescription == input.ServiceDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ServiceLocationFilter),  e => e.ServiceLocation == input.ServiceLocationFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ServiceCustomerFilter),  e => e.ServiceCustomer == input.ServiceCustomerFilter)
						.WhereIf(input.MinDateOfServiceFilter != null, e => e.DateOfService >= input.MinDateOfServiceFilter)
						.WhereIf(input.MaxDateOfServiceFilter != null, e => e.DateOfService <= input.MaxDateOfServiceFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FieldStaffFilter),  e => e.FieldStaff == input.FieldStaffFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LegalIssueFilter),  e => e.LegalIssue == input.LegalIssueFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ExternalAuthorityFilter),  e => e.ExternalAuthority == input.ExternalAuthorityFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.JurisdictionFilter),  e => e.Jurisdiction == input.JurisdictionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CaseIdFilter),  e => e.CaseId == input.CaseIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.SupplierNameFilter),  e => e.SupplierName == input.SupplierNameFilter)
						.WhereIf(input.MinSupplierIdFilter != null, e => e.SupplierId >= input.MinSupplierIdFilter)
						.WhereIf(input.MaxSupplierIdFilter != null, e => e.SupplierId <= input.MaxSupplierIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.SupplierContactFilter),  e => e.SupplierContact == input.SupplierContactFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.SupplierLocationFilter),  e => e.SupplierLocation == input.SupplierLocationFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.POIdFilter),  e => e.POId == input.POIdFilter)
						.WhereIf(input.MinDateofProductFilter != null, e => e.DateofProduct >= input.MinDateofProductFilter)
						.WhereIf(input.MaxDateofProductFilter != null, e => e.DateofProduct <= input.MaxDateofProductFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.EquipmentNameFilter),  e => e.EquipmentName == input.EquipmentNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.EquipmentIdFilter),  e => e.EquipmentId == input.EquipmentIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.EquipmentLocationFilter),  e => e.EquipmentLocation == input.EquipmentLocationFilter)
						.WhereIf(input.MinEquipmentIssueTypeFilter != null, e => e.EquipmentIssueType >= input.MinEquipmentIssueTypeFilter)
						.WhereIf(input.MaxEquipmentIssueTypeFilter != null, e => e.EquipmentIssueType <= input.MaxEquipmentIssueTypeFilter)
						.WhereIf(input.MinHSEIssueTypeFilter != null, e => e.HSEIssueType >= input.MinHSEIssueTypeFilter)
						.WhereIf(input.MaxHSEIssueTypeFilter != null, e => e.HSEIssueType <= input.MaxHSEIssueTypeFilter)
						.WhereIf(input.MinHSEIssueSubTypeFilter != null, e => e.HSEIssueSubType >= input.MinHSEIssueSubTypeFilter)
						.WhereIf(input.MaxHSEIssueSubTypeFilter != null, e => e.HSEIssueSubType <= input.MaxHSEIssueSubTypeFilter)
						.WhereIf(input.MinEquipmentTypeFilter != null, e => e.EquipmentType >= input.MinEquipmentTypeFilter)
						.WhereIf(input.MaxEquipmentTypeFilter != null, e => e.EquipmentType <= input.MaxEquipmentTypeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.SupplierEmailFilter),  e => e.SupplierEmail == input.SupplierEmailFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.NCSubjectFilter),  e => e.NCSubject == input.NCSubjectFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.NCDescriptionFilter),  e => e.NCDescription == input.NCDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.NCSignatureFilter),  e => e.NCSignature == input.NCSignatureFilter)
						//.WhereIf(!string.IsNullOrWhiteSpace(input.IsAcceptedFilter),  e => (input.IsAcceptedFilter == e.IsAccepted) )
						.WhereIf(!string.IsNullOrWhiteSpace(input.IsAcceptedReasonFilter),  e => e.IsAcceptedReason == input.IsAcceptedReasonFilter)
						.WhereIf(input.IsReassignFilter > -1,  e => (input.IsReassignFilter == 1 && e.IsReassign) || (input.IsReassignFilter == 0 && !e.IsReassign) )
						.WhereIf(!string.IsNullOrWhiteSpace(input.MRSignatureFilter),  e => e.MRSignature == input.MRSignatureFilter)
						.WhereIf(input.MinCorrectionDueDateFilter != null, e => e.CorrectionDueDate >= input.MinCorrectionDueDateFilter)
						.WhereIf(input.MaxCorrectionDueDateFilter != null, e => e.CorrectionDueDate <= input.MaxCorrectionDueDateFilter)
						.WhereIf(input.MinCorrectionStatusFilter != null, e => e.CorrectionStatus >= input.MinCorrectionStatusFilter)
						.WhereIf(input.MaxCorrectionStatusFilter != null, e => e.CorrectionStatus <= input.MaxCorrectionStatusFilter)
						.WhereIf(input.MinCorrectionVerificationDueDateFilter != null, e => e.CorrectionVerificationDueDate >= input.MinCorrectionVerificationDueDateFilter)
						.WhereIf(input.MaxCorrectionVerificationDueDateFilter != null, e => e.CorrectionVerificationDueDate <= input.MaxCorrectionVerificationDueDateFilter)
						.WhereIf(input.MinCorrectionVerificationStatusFilter != null, e => e.CorrectionVerificationStatus >= input.MinCorrectionVerificationStatusFilter)
						.WhereIf(input.MaxCorrectionVerificationStatusFilter != null, e => e.CorrectionVerificationStatus <= input.MaxCorrectionVerificationStatusFilter)
						.WhereIf(input.MinInvestigationDueDateFilter != null, e => e.InvestigationDueDate >= input.MinInvestigationDueDateFilter)
						.WhereIf(input.MaxInvestigationDueDateFilter != null, e => e.InvestigationDueDate <= input.MaxInvestigationDueDateFilter)
						.WhereIf(input.MinInvestigationStatusFilter != null, e => e.InvestigationStatus >= input.MinInvestigationStatusFilter)
						.WhereIf(input.MaxInvestigationStatusFilter != null, e => e.InvestigationStatus <= input.MaxInvestigationStatusFilter)
						.WhereIf(input.MinReviewAndApproveDateFilter != null, e => e.ReviewAndApproveDate >= input.MinReviewAndApproveDateFilter)
						.WhereIf(input.MaxReviewAndApproveDateFilter != null, e => e.ReviewAndApproveDate <= input.MaxReviewAndApproveDateFilter)
						.WhereIf(input.MinReviewAndApproveStatusFilter != null, e => e.ReviewAndApproveStatus >= input.MinReviewAndApproveStatusFilter)
						.WhereIf(input.MaxReviewAndApproveStatusFilter != null, e => e.ReviewAndApproveStatus <= input.MaxReviewAndApproveStatusFilter)
						.WhereIf(input.MinCorrectiveDateFilter != null, e => e.CorrectiveDate >= input.MinCorrectiveDateFilter)
						.WhereIf(input.MaxCorrectiveDateFilter != null, e => e.CorrectiveDate <= input.MaxCorrectiveDateFilter)
						.WhereIf(input.MinCorrectiveStatusFilter != null, e => e.CorrectiveStatus >= input.MinCorrectiveStatusFilter)
						.WhereIf(input.MaxCorrectiveStatusFilter != null, e => e.CorrectiveStatus <= input.MaxCorrectiveStatusFilter)
						.WhereIf(input.MinReviewAndVerificationDateFilter != null, e => e.ReviewAndVerificationDate >= input.MinReviewAndVerificationDateFilter)
						.WhereIf(input.MaxReviewAndVerificationDateFilter != null, e => e.ReviewAndVerificationDate <= input.MaxReviewAndVerificationDateFilter)
						.WhereIf(input.MinReviewAndVerificationStatusFilter != null, e => e.ReviewAndVerificationStatus >= input.MinReviewAndVerificationStatusFilter)
						.WhereIf(input.MaxReviewAndVerificationStatusFilter != null, e => e.ReviewAndVerificationStatus <= input.MaxReviewAndVerificationStatusFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectionDescriptionFilter),  e => e.CorrectionDescription == input.CorrectionDescriptionFilter)
						.WhereIf(input.MinCorrectionImplementationDateFilter != null, e => e.CorrectionImplementationDate >= input.MinCorrectionImplementationDateFilter)
						.WhereIf(input.MaxCorrectionImplementationDateFilter != null, e => e.CorrectionImplementationDate <= input.MaxCorrectionImplementationDateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectionSingatureFilter),  e => e.CorrectionSingature == input.CorrectionSingatureFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ReviewAndVerficationDescriptionFilter),  e => e.ReviewAndVerficationDescription == input.ReviewAndVerficationDescriptionFilter)
						.WhereIf(input.MinReviewAndVerficationDateFilter != null, e => e.ReviewAndVerficationDate >= input.MinReviewAndVerficationDateFilter)
						.WhereIf(input.MaxReviewAndVerficationDateFilter != null, e => e.ReviewAndVerficationDate <= input.MaxReviewAndVerficationDateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ReviewAndVerficationSignatureFilter),  e => e.ReviewAndVerficationSignature == input.ReviewAndVerficationSignatureFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.InvestigationDescriptionFilter),  e => e.InvestigationDescription == input.InvestigationDescriptionFilter)
						.WhereIf(input.MinRCAMethodFilter != null, e => e.RCAMethod >= input.MinRCAMethodFilter)
						.WhereIf(input.MaxRCAMethodFilter != null, e => e.RCAMethod <= input.MaxRCAMethodFilter)
						.WhereIf(input.IsConclusionFilter > -1,  e => (input.IsConclusionFilter == 1 && e.IsConclusion) || (input.IsConclusionFilter == 0 && !e.IsConclusion) )
						.WhereIf(!string.IsNullOrWhiteSpace(input.ConclusionReasonFilter),  e => e.ConclusionReason == input.ConclusionReasonFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectiveDescriptionFilter),  e => e.CorrectiveDescription == input.CorrectiveDescriptionFilter)
						//.WhereIf(input.IsProposedRequiredFilter > -1,  e => (input.IsProposedRequiredFilter == 1 && e.IsProposedRequired) || (input.IsProposedRequiredFilter == 0 && !e.IsProposedRequired) )
						.WhereIf(input.MinRCADateFilter != null, e => e.RCADate >= input.MinRCADateFilter)
						.WhereIf(input.MaxRCADateFilter != null, e => e.RCADate <= input.MaxRCADateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RCASignatureFilter),  e => e.RCASignature == input.RCASignatureFilter)
						.WhereIf(input.IsReviewAndApprovedFilter > -1,  e => (input.IsReviewAndApprovedFilter == 1 && e.IsReviewAndApproved) || (input.IsReviewAndApprovedFilter == 0 && !e.IsReviewAndApproved) )
						.WhereIf(!string.IsNullOrWhiteSpace(input.ReviewAndApprovedSignatureFilter),  e => e.ReviewAndApprovedSignature == input.ReviewAndApprovedSignatureFilter)
						.WhereIf(input.MinCorrectiveActionIdFilter != null, e => e.CorrectiveActionId >= input.MinCorrectiveActionIdFilter)
						.WhereIf(input.MaxCorrectiveActionIdFilter != null, e => e.CorrectiveActionId <= input.MaxCorrectiveActionIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectiveActionCommentsFilter),  e => e.CorrectiveActionComments == input.CorrectiveActionCommentsFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectiveActionSignatureFilter),  e => e.CorrectiveActionSignature == input.CorrectiveActionSignatureFilter)
						.WhereIf(input.MinCorrectiveActionDateFilter != null, e => e.CorrectiveActionDate >= input.MinCorrectiveActionDateFilter)
						.WhereIf(input.MaxCorrectiveActionDateFilter != null, e => e.CorrectiveActionDate <= input.MaxCorrectiveActionDateFilter)
						.WhereIf(input.IsRequiredFilter > -1,  e => (input.IsRequiredFilter == 1 && e.IsRequired) || (input.IsRequiredFilter == 0 && !e.IsRequired) )
						.WhereIf(input.IsConcernedFilter > -1,  e => (input.IsConcernedFilter == 1 && e.IsConcerned) || (input.IsConcernedFilter == 0 && !e.IsConcerned) )
						.WhereIf(input.IsNotifiedFilter > -1,  e => (input.IsNotifiedFilter == 1 && e.IsNotified) || (input.IsNotifiedFilter == 0 && !e.IsNotified) )
						//.WhereIf(input.IsEffectiveFilter > -1,  e => (input.IsEffectiveFilter == 1 && e.IsEffective) || (input.IsEffectiveFilter == 0 && !e.IsEffective) )
						.WhereIf(!string.IsNullOrWhiteSpace(input.ActionSignatureFilter),  e => e.ActionSignature == input.ActionSignatureFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.InternalAuditScheduleAuditPurposeFilter), e => e.InternalAuditScheduleFk != null && e.InternalAuditScheduleFk.AuditPurpose == input.InternalAuditScheduleAuditPurposeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.ProductionOrganizationUnitFk != null && e.ProductionOrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DocumentManagementDocumentNameFilter), e => e.DocumentManagementFk != null && e.DocumentManagementFk.DocumentName == input.DocumentManagementDocumentNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayName2Filter), e => e.EquipmentOrganizationUnitFk != null && e.EquipmentOrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayName2Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.HRUserFk != null && e.HRUserFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayName3Filter), e => e.NCOrganizationUnitFk != null && e.NCOrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayName3Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.ReassignUserFk != null && e.ReassignUserFk.Name == input.UserName2Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName3Filter), e => e.CorrectionAssignedToFk != null && e.CorrectionAssignedToFk.Name == input.UserName3Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName4Filter), e => e.CorrectionVerificationUserFk != null && e.CorrectionVerificationUserFk.Name == input.UserName4Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName5Filter), e => e.InvestigationUserFk != null && e.InvestigationUserFk.Name == input.UserName5Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName6Filter), e => e.ReviewAndApproveUserFk != null && e.ReviewAndApproveUserFk.Name == input.UserName6Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName7Filter), e => e.CorrectiveUserFk != null && e.CorrectiveUserFk.Name == input.UserName7Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName8Filter), e => e.ReviewAndVerificationUserFk != null && e.ReviewAndVerificationUserFk.Name == input.UserName8Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName9Filter), e => e.CorrectionActionTakekByFk != null && e.CorrectionActionTakekByFk.Name == input.UserName9Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName10Filter), e => e.ReviewAndVerficationUserFk != null && e.ReviewAndVerficationUserFk.Name == input.UserName10Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName11Filter), e => e.ReviewAndApprovedByFk != null && e.ReviewAndApprovedByFk.Name == input.UserName11Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName12Filter), e => e.CorrectiveActionByFk != null && e.CorrectiveActionByFk.Name == input.UserName12Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName13Filter), e => e.SentbackUserFk != null && e.SentbackUserFk.Name == input.UserName13Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName14Filter), e => e.ActionVerfiedUserFk != null && e.ActionVerfiedUserFk.Name == input.UserName14Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayName4Filter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayName4Filter);

			var query = (from o in filteredCorrectiveActions
                         join o1 in _lookup_ncSourceRepository.GetAll() on o.NCSourceId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_internalAuditScheduleRepository.GetAll() on o.InternalAuditScheduleId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         join o3 in _lookup_organizationUnitRepository.GetAll() on o.ProductionOrganizationUnitId equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()
                         
                         join o4 in _lookup_documentManagementRepository.GetAll() on o.DocumentManagementId equals o4.Id into j4
                         from s4 in j4.DefaultIfEmpty()
                         
                         join o5 in _lookup_organizationUnitRepository.GetAll() on o.EquipmentOrganizationUnitId equals o5.Id into j5
                         from s5 in j5.DefaultIfEmpty()
                         
                         join o6 in _lookup_userRepository.GetAll() on o.HRUserId equals o6.Id into j6
                         from s6 in j6.DefaultIfEmpty()
                         
                         join o7 in _lookup_organizationUnitRepository.GetAll() on o.NCOrganizationUnitId equals o7.Id into j7
                         from s7 in j7.DefaultIfEmpty()
                         
                         join o8 in _lookup_userRepository.GetAll() on o.ReassignUserId equals o8.Id into j8
                         from s8 in j8.DefaultIfEmpty()
                         
                         join o9 in _lookup_userRepository.GetAll() on o.CorrectionAssignedTo equals o9.Id into j9
                         from s9 in j9.DefaultIfEmpty()
                         
                         join o10 in _lookup_userRepository.GetAll() on o.CorrectionVerificationUserID equals o10.Id into j10
                         from s10 in j10.DefaultIfEmpty()
                         
                         join o11 in _lookup_userRepository.GetAll() on o.InvestigationUserId equals o11.Id into j11
                         from s11 in j11.DefaultIfEmpty()
                         
                         join o12 in _lookup_userRepository.GetAll() on o.ReviewAndApproveUserId equals o12.Id into j12
                         from s12 in j12.DefaultIfEmpty()
                         
                         join o13 in _lookup_userRepository.GetAll() on o.CorrectiveUserId equals o13.Id into j13
                         from s13 in j13.DefaultIfEmpty()
                         
                         join o14 in _lookup_userRepository.GetAll() on o.ReviewAndVerificationUserId equals o14.Id into j14
                         from s14 in j14.DefaultIfEmpty()
                         
                         join o15 in _lookup_userRepository.GetAll() on o.CorrectionActionTakekById equals o15.Id into j15
                         from s15 in j15.DefaultIfEmpty()
                         
                         join o16 in _lookup_userRepository.GetAll() on o.ReviewAndVerficationUserId equals o16.Id into j16
                         from s16 in j16.DefaultIfEmpty()
                         
                         join o17 in _lookup_userRepository.GetAll() on o.ReviewAndApprovedById equals o17.Id into j17
                         from s17 in j17.DefaultIfEmpty()
                         
                         join o18 in _lookup_userRepository.GetAll() on o.CorrectiveActionById equals o18.Id into j18
                         from s18 in j18.DefaultIfEmpty()
                         
                         join o19 in _lookup_userRepository.GetAll() on o.SentbackUserId equals o19.Id into j19
                         from s19 in j19.DefaultIfEmpty()
                         
                         join o20 in _lookup_userRepository.GetAll() on o.ActionVerfiedUserId equals o20.Id into j20
                         from s20 in j20.DefaultIfEmpty()
                         
                         join o21 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o21.Id into j21
                         from s21 in j21.DefaultIfEmpty()
                         
                         select new GetCorrectiveActionForViewDto() { 
							CorrectiveAction = new CorrectiveActionDto
							{
                                NCCategoryId = o.NCCategoryId,
                                CustomerName = o.CustomerName,
                                CustomerId = o.CustomerId,
                                CustomerRepresentative = o.CustomerRepresentative,
                                CustomerContact = o.CustomerContact,
                                CustomerEmail = o.CustomerEmail,
                                ProcessDescription = o.ProcessDescription,
                                ProcessLocation = o.ProcessLocation,
                                ProductDescription = o.ProductDescription,
                                BatchNo = o.BatchNo,
                                ProductionDate = o.ProductionDate,
                                DesignDescription = o.DesignDescription,
                                DesignFileNo = o.DesignFileNo,
                                CurrentVersion = o.CurrentVersion,
                                ServiceDescription = o.ServiceDescription,
                                ServiceLocation = o.ServiceLocation,
                                ServiceCustomer = o.ServiceCustomer,
                                DateOfService = o.DateOfService,
                                FieldStaff = o.FieldStaff,
                                LegalIssue = o.LegalIssue,
                                ExternalAuthority = o.ExternalAuthority,
                                Jurisdiction = o.Jurisdiction,
                                CaseId = o.CaseId,
                                SupplierName = o.SupplierName,
                                SupplierId = o.SupplierId,
                                SupplierContact = o.SupplierContact,
                                SupplierLocation = o.SupplierLocation,
                                POId = o.POId,
                                DateofProduct = o.DateofProduct,
                                EquipmentName = o.EquipmentName,
                                EquipmentId = o.EquipmentId,
                                EquipmentLocation = o.EquipmentLocation,
                                EquipmentIssueType = o.EquipmentIssueType,
                                HSEIssueType = o.HSEIssueType,
                                HSEIssueSubType = o.HSEIssueSubType,
                                EquipmentType = o.EquipmentType,
                                SupplierEmail = o.SupplierEmail,
                                NCSubject = o.NCSubject,
                                NCDescription = o.NCDescription,
                                NCSignature = o.NCSignature,
                                IsAccepted = o.IsAccepted,
                                IsAcceptedReason = o.IsAcceptedReason,
                                IsReassign = o.IsReassign,
                                MRSignature = o.MRSignature,
                                CorrectionDueDate = o.CorrectionDueDate,
                                CorrectionStatus = o.CorrectionStatus,
                                CorrectionVerificationDueDate = o.CorrectionVerificationDueDate,
                                CorrectionVerificationStatus = o.CorrectionVerificationStatus,
                                InvestigationDueDate = o.InvestigationDueDate,
                                InvestigationStatus = o.InvestigationStatus,
                                ReviewAndApproveDate = o.ReviewAndApproveDate,
                                ReviewAndApproveStatus = o.ReviewAndApproveStatus,
                                CorrectiveDate = o.CorrectiveDate,
                                CorrectiveStatus = o.CorrectiveStatus,
                                ReviewAndVerificationDate = o.ReviewAndVerificationDate,
                                ReviewAndVerificationStatus = o.ReviewAndVerificationStatus,
                                CorrectionDescription = o.CorrectionDescription,
                                CorrectionImplementationDate = o.CorrectionImplementationDate,
                                CorrectionSingature = o.CorrectionSingature,
                                ReviewAndVerficationDescription = o.ReviewAndVerficationDescription,
                                ReviewAndVerficationDate = o.ReviewAndVerficationDate,
                                ReviewAndVerficationSignature = o.ReviewAndVerficationSignature,
                                InvestigationDescription = o.InvestigationDescription,
                                RCAMethod = o.RCAMethod,
                                IsConclusion = o.IsConclusion,
                                ConclusionReason = o.ConclusionReason,
                                CorrectiveDescription = o.CorrectiveDescription,
                                IsProposedRequired = o.IsProposedRequired,
                                RCADate = o.RCADate,
                                RCASignature = o.RCASignature,
                                IsReviewAndApproved = o.IsReviewAndApproved,
                                ReviewAndApprovedSignature = o.ReviewAndApprovedSignature,
                                CorrectiveActionId = o.CorrectiveActionId,
                                CorrectiveActionComments = o.CorrectiveActionComments,
                                CorrectiveActionSignature = o.CorrectiveActionSignature,
                                CorrectiveActionDate = o.CorrectiveActionDate,
                                IsRequired = o.IsRequired,
                                IsConcerned = o.IsConcerned,
                                IsNotified = o.IsNotified,
                                IsEffective = o.IsEffective,
                                ActionSignature = o.ActionSignature,
                                Id = o.Id
							},
                         	NCSourceName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	InternalAuditScheduleAuditPurpose = s2 == null || s2.AuditPurpose == null ? "" : s2.AuditPurpose.ToString(),
                         	OrganizationUnitDisplayName = s3 == null || s3.DisplayName == null ? "" : s3.DisplayName.ToString(),
                         	DocumentManagementDocumentName = s4 == null || s4.DocumentName == null ? "" : s4.DocumentName.ToString(),
                         	OrganizationUnitDisplayName2 = s5 == null || s5.DisplayName == null ? "" : s5.DisplayName.ToString(),
                         	UserName = s6 == null || s6.Name == null ? "" : s6.Name.ToString(),
                         	OrganizationUnitDisplayName3 = s7 == null || s7.DisplayName == null ? "" : s7.DisplayName.ToString(),
                         	UserName2 = s8 == null || s8.Name == null ? "" : s8.Name.ToString(),
                         	UserName3 = s9 == null || s9.Name == null ? "" : s9.Name.ToString(),
                         	UserName4 = s10 == null || s10.Name == null ? "" : s10.Name.ToString(),
                         	UserName5 = s11 == null || s11.Name == null ? "" : s11.Name.ToString(),
                         	UserName6 = s12 == null || s12.Name == null ? "" : s12.Name.ToString(),
                         	UserName7 = s13 == null || s13.Name == null ? "" : s13.Name.ToString(),
                         	UserName8 = s14 == null || s14.Name == null ? "" : s14.Name.ToString(),
                         	UserName9 = s15 == null || s15.Name == null ? "" : s15.Name.ToString(),
                         	UserName10 = s16 == null || s16.Name == null ? "" : s16.Name.ToString(),
                         	UserName11 = s17 == null || s17.Name == null ? "" : s17.Name.ToString(),
                         	UserName12 = s18 == null || s18.Name == null ? "" : s18.Name.ToString(),
                         	UserName13 = s19 == null || s19.Name == null ? "" : s19.Name.ToString(),
                         	UserName14 = s20 == null || s20.Name == null ? "" : s20.Name.ToString(),
                         	OrganizationUnitDisplayName4 = s21 == null || s21.DisplayName == null ? "" : s21.DisplayName.ToString()
						 });


            var correctiveActionListDtos = await query.ToListAsync();

            return _correctiveActionsExcelExporter.ExportToFile(correctiveActionListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_CorrectiveActions)]
			public async Task<List<CorrectiveActionNCSourceLookupTableDto>> GetAllNCSourceForTableDropdown()
			{
				return await _lookup_ncSourceRepository.GetAll()
					.Select(ncSource => new CorrectiveActionNCSourceLookupTableDto
					{
						Id = ncSource.Id,
						DisplayName = ncSource == null || ncSource.Name == null ? "" : ncSource.Name.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_CorrectiveActions)]
			public async Task<List<CorrectiveActionInternalAuditScheduleLookupTableDto>> GetAllInternalAuditScheduleForTableDropdown()
			{
				return await _lookup_internalAuditScheduleRepository.GetAll().Where(c=>c.Status !=4 || c.Status==6)
					.Select(internalAuditSchedule => new CorrectiveActionInternalAuditScheduleLookupTableDto
					{
						Id = internalAuditSchedule.Id,
						DisplayName = internalAuditSchedule == null || internalAuditSchedule.AutoCode == null ? "" : internalAuditSchedule.AutoCode.ToString()
					}).ToListAsync();

            //var InterauditId = (from a in _internalAuditPlanRepository.GetAll()
            //                    where a.InternalAuditScheduleId == id
            //                    select a.Id).FirstOrDefault();
            //var model = await _correctiveActionsAppService.GetAllFindingDropdown(InterauditId);

            //return Json(model);
            //return await _auditFindingRepository.GetAll().Where(c => c.InternalAuditPlanId == id)
            //.Select(user => new CorrectiveActionUserLookupTableDto
            //{
            //    Id = user.Id,
            //    DisplayName = user == null || user.Finding == null ? "" : user.Finding.ToString()
            //}).ToListAsync();


        }
        [AbpAuthorize(AppPermissions.Pages_CorrectiveActions)]
        public async Task<List<CorrectiveActionInternalAuditScheduleLookupTableDto>> GetAllInternalAuditScheduleForTableDropdown1()
        {
            return await _lookup_internalAuditScheduleRepository.GetAll()
                .Where(c => c.Status != 4 || c.Status == 6)
                .Where(schedule =>
                    _internalAuditPlanRepository.GetAll().Any(a =>
                        a.InternalAuditScheduleId == schedule.Id &&
                        _auditFindingRepository.GetAll().Any(f => f.InternalAuditPlanId == a.Id)
                    )
                ).Select(internalAuditSchedule => new CorrectiveActionInternalAuditScheduleLookupTableDto
                {
                    Id = internalAuditSchedule.Id,
                    DisplayName = internalAuditSchedule == null || internalAuditSchedule.AutoCode == null ? "" : internalAuditSchedule.AutoCode.ToString()
                }).ToListAsync();
        }

        public async Task<IEnumerable<SelectListItem>> GetAllOrganizationUnitForTableDropdown()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllDepartmentByCompany", parameters);


            var selectListGroups = data
            .Where(c => c.ParentId == null)
            .Select(i => new
            {
                Code = i.Code,
                Group = new SelectListGroup { Name = i.DisplayName }
            })
            .ToDictionary(x => x.Code, x => x.Group);

            // Create the SelectListItems with appropriate groups  
            var selectListItems = data
            .Where(user => user.ParentId != null) // Exclude parent items from the dropdown  
            .Select(user => new SelectListItem
            {
                Value = user.Id.ToString(),
                Text = user.DisplayName,
                Group = selectListGroups.FirstOrDefault(g => user.Code.StartsWith(g.Key)).Value
            })
            .ToList();
            //var selectListItems = data
            //    .Where(user => user.ParentId != null || data.Any(child => child.ParentId == user.Id))
            //    .Select(user => new SelectListItem
            //    {
            //        Value = user.Id.ToString(),
            //        Text = user.DisplayName,
            //        Group = user.ParentId == null ? null : selectListGroups.FirstOrDefault(g => user.Code.StartsWith(g.Key)).Value
            //    })
            //    .ToList();

            return selectListItems;
        }

        [AbpAuthorize(AppPermissions.Pages_CorrectiveActions)]
			public async Task<List<CorrectiveActionDocumentManagementLookupTableDto>> GetAllDocumentManagementForTableDropdown()
			{
				return await _lookup_documentManagementRepository.GetAll()
					.Select(documentManagement => new CorrectiveActionDocumentManagementLookupTableDto
					{
						Id = documentManagement.Id,
						DisplayName = documentManagement == null || documentManagement.DocumentName == null ? "" : documentManagement.DocumentName.ToString()
					}).ToListAsync();
			}
							
			public async Task<IEnumerable<SelectListItem>> GetAllUserForTableDropdown()
			{
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartment", parameters);
            var selectListGroups = data
                    .Select(i => i.Department)
                    .Distinct()
                    .ToDictionary(i => i,
                        i => new SelectListGroup
                        {
                            Name = i
                        });
            return data
                       .Select(user => new SelectListItem
                       {
                           Value = user.Id.ToString(),
                           Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
                           Group = selectListGroups[user.Department],
                           Disabled = !user.ActivateLogin
                       });

        }
        public async Task<Tuple<Byte[], string>> DownloadDocument(string url)
        {

            //https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
            // Connect to Azure
            var container = await _blobMethods.SetUpContainer();

            var blob = await _blobMethods.DownloadToByteArray(container, url);


            return blob;
        }

        public async Task<bool> DeleteDocument(string url)
        {

            //https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
            // Connect to Azure
            var container = await _blobMethods.SetUpContainer();

            var blob = await _blobMethods.DeleteBlob(container, url);


            return blob;
        }
        public async Task<int> MakeFolder(int Id)
        {

            var projectChk = await _projectRepository.FirstOrDefaultAsync(c => c.Name == "Corrective Action" && c.ParentId==Id);
            if (projectChk == null)
            {
                var project = new Project();
                project.Name = "Corrective Action";
                project.ParentId = Id;
                project.Icon = "fas fa-folder text-warning";
                if (AbpSession.TenantId != null)
                {
                    project.TenantId = (int?)AbpSession.TenantId;
                }

                project.Code = await GetNextChildCodeAsync(project.ParentId);
                project.AccessType = 2;
                project.Type = 3;
                return await _projectRepository.InsertAndGetIdAsync(project);
           
               
            }
            else
            {
                return projectChk.Id;
            }
        }

        public async Task<IEnumerable<Employee>> UserListWithDepartment()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = ObjectMapper.Map<List<Employee>>(await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartment", parameters));
            var groupedData = data.GroupBy(c => new { c.DisplayName, c.Id, c.ParentId }).ToList();
            List<Employee> result = new List<Employee>();

            foreach (var group in groupedData)
            {
                var parentNode = new Employee
                {
                    Id = group.Key.Id,
                    ParentId = group.Key.ParentId,
                    Fullname = group.Key.DisplayName,
                    Icon = "home",
                    Expanded = false,
                    HasTeam = true,
                    selectable = false,
                };
                result.Add(parentNode);
                if (group.Key.ParentId != null)
                {
                    foreach (var itm in group)
                    {
                        var childNode = new Employee
                        {
                            Id = (itm.Id + "-" + itm.UserId),
                            ParentId = group.Key.Id,
                            UserId = itm.UserId,
                            Fullname = itm.Fullname,
                            DesignationTitle = itm.DesignationTitle,
                            Expanded = false,
                            HasTeam = true,
                            selectable = true,
                        };
                        result.Add(childNode);
                    }
                }


            }
            return result;

        }


        public async Task<IEnumerable<Employee>> UserListWithDepartments()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = ObjectMapper.Map<List<Employee>>(await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartment", parameters));
            var groupedData = data.GroupBy(c => new { c.DisplayName, c.Id, c.ParentId }).ToList();
            List<Employee> result = new List<Employee>();

            foreach (var group in groupedData)
            {
                var parentNode = new Employee
                {
                    Id = "OU-" + group.Key.Id,
                    ParentId = group.Key.ParentId != null ? "OU-" + group.Key.ParentId : null,
                    Fullname = group.Key.DisplayName,
                    Icon = "home",
                    Expanded = false,
                    HasTeam = true,
                    selectable = false,
                };
                result.Add(parentNode);
                if (group.Key.ParentId != null)
                {
                    foreach (var itm in group)
                    {
                        var childNode = new Employee
                        {
                            Id = itm.UserId,
                            ParentId = "OU-" + group.Key.Id, // Ensure ParentId matches the parent node's ID  
                            UserId = itm.UserId,
                            Fullname = itm.Fullname,
                            DesignationTitle = itm.DesignationTitle,
                            Expanded = false,
                            HasTeam = true,
                            selectable = true,
                        };
                        result.Add(childNode);
                    }
                }


            }
            return result;

        }

        public async Task<List<CorrectiveActionUserLookupTableDto>> GetAllUserWithoutForTableDropdown()
        {
          
                return await _lookup_userRepository.GetAll()
               .Select(user => new CorrectiveActionUserLookupTableDto
               {
                   Id = user.Id,
                   DisplayName = user == null || user.FullName == null ? "" : user.FullName.ToString()
               }).ToListAsync();
            
           
        }

        public async Task<List<CorrectiveActionUserLookupTableDto>> GetAllFindingDropdown(int id)
        {
            return await _auditFindingRepository.GetAll().Where(c=>c.InternalAuditPlanId== id)
                .Select(user => new CorrectiveActionUserLookupTableDto
                {
                    Id = user.Id,
                    DisplayName = user == null || user.Finding == null ? "" : user.Finding.ToString()
                }).ToListAsync();
        }



        public async Task<dynamic> CARChartYTD()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("CARChartYTD", parameters);

            return data;

        }
        public async Task<dynamic> CARCountByStatus()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("ByCARCountByStatus", parameters);

            return data;

        }
        public virtual async Task<string> GetNextChildCodeAsync(int? parentId)
        {
            Project project = await GetLastChildOrNullAsync(parentId);
            if (project == null)
            {
                string parentCode = (!parentId.HasValue) ? null : (await GetCodeAsync(parentId.Value));
                return Project.AppendCode(parentCode, Project.CreateCode(1));
            }

            return Project.CalculateNextCode(project.Code);
        }
        public virtual async Task<Project> GetLastChildOrNullAsync(int? parentId)
        {
            IOrderedQueryable<Project> queryable = from ou in _projectRepository.GetAll()
                                                   where ou.ParentId == parentId
                                                   orderby ou.Code descending
                                                   select ou;
            return await AsyncQueryableExecuter.FirstOrDefaultAsync(queryable);
        }

        public virtual async Task<string> GetCodeAsync(int id)
        {
            return (await _projectRepository.GetAsync(id)).Code;
        }
        public async Task<dynamic> CARByDepartmentChart()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("CARByDepartmentChart", parameters);

            return data;

        }
        public async Task<dynamic> ByCARCategoryChart()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("ByCARCategoryChart", parameters);

            return data;

        }
        public async Task<dynamic> ByCARSourceChart()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("ByCARSourceChart", parameters);

            return data;

        }

        public async Task<dynamic> ByCARCountBySource()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("ByCARCountBySource", parameters);

            return data;

        }


        public async Task<dynamic> CARStatusByDepartmentChart()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("CARStatusByDepartmentChart", parameters);

            return data;

        }

        public async Task<dynamic> CARCategoryByDepartmentChart()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("CARCategoryByDepartmentChart", parameters);

            return data;

        }

        public async Task<dynamic> CARIssuanceByMonth()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("CARIssuanceByMonth", parameters);

            return data;

        }

        public async Task<dynamic> CARIssuanceByMonthByDepartment()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("CARIssuanceByMonthByDepartment", parameters);

            return data;

        }
        public async Task<GetCorrectiveActionReportDto> GetCorrectiveActionForReport(EntityDto input)
        {

            var correctiveAction = await _correctiveActionRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetCorrectiveActionReportDto { CorrectiveAction = ObjectMapper.Map<CreateOrEditCorrectiveActionDto>(correctiveAction) };

            var data = await UserManager.GetUsersInRoleAsync(StaticRoleNames.Tenants.ManagementRepresentative);
            if (data.Count > 0)
                output.CorrectiveAction.IsMR = true;
            output.MyFiles = await GetFilesInSubfolder("CorrectiveAction/" + correctiveAction.Id);
            int index = 1; // Initialize outside the loop
            foreach (var file in output.MyFiles)
            {
                if (!string.IsNullOrEmpty(file.FileName))
                {
                    var splitValues = file.FileName.Split(','); // Adjust delimiter if needed
                    var fileExtension = file.FileExtension;

                    foreach (var splitValue in splitValues)
                    {
                        string fileNameWithExt = splitValue + fileExtension;

                        // Assign to the correct property based on index
                        switch (index)
                        {
                            case 1: output.FileName1 = fileNameWithExt; break;
                            case 2: output.FileName2 = fileNameWithExt; break;
                            case 3: output.FileName3 = fileNameWithExt; break;
                            case 4: output.FileName4 = fileNameWithExt; break;
                            case 5: output.FileName5 = fileNameWithExt; break;
                            case 6: output.FileName6 = fileNameWithExt; break;
                            default: break; // Ignore if more than 6
                        }

                        index++; // Increment index for next assignment
                        if (index > 6) break; // Stop if all properties are filled
                    }
                }
            }
            // foreach (var file in output.MyFiles)
            // {
            //if (!string.IsNullOrEmpty(file.FileName)) 
            //{
            //    var key = Path.GetFileNameWithoutExtension(file.FileName); 
            //    var value = file.FileName; 
            //    output.check[key] = value; 
            //}
            // }  
            
            //int totalCount = output.check.Count;

            output.TestLogo = correctiveAction.TenantId;
            output.TenantId = correctiveAction.TenantId;
            output.UserId = AbpSession.UserId;
            if (output.CorrectiveAction.NCSourceId != null)
            {
                var _lookupNCSource = await _lookup_ncSourceRepository.FirstOrDefaultAsync((int)output.CorrectiveAction.NCSourceId);
                output.NCSourceName = _lookupNCSource?.Name?.ToString();
            }
           
            if (output.CorrectiveAction.InternalAuditScheduleId != null)
            {
                var _lookupInternalAuditSchedule = await _lookup_internalAuditScheduleRepository.FirstOrDefaultAsync((int)output.CorrectiveAction.InternalAuditScheduleId);
                output.InternalAuditScheduleAuditPurpose = _lookupInternalAuditSchedule?.AutoCode?.ToString();
            }
            if (output.CorrectiveAction.FindingId != null)
            {
                var _lookupAuditFinding = await _auditFindingRepository.FirstOrDefaultAsync((int)output.CorrectiveAction.FindingId);
                output.AuditFinding = _lookupAuditFinding?.Finding?.ToString();
            }
            if (output.CorrectiveAction.ProductionOrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ProductionOrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

            if (output.CorrectiveAction.DocumentManagementId != null)
            {
                var _lookupDocumentManagement = await _lookup_documentManagementRepository.FirstOrDefaultAsync((int)output.CorrectiveAction.DocumentManagementId);
                output.DocumentManagementDocumentName = _lookupDocumentManagement?.DocumentName?.ToString();
            }

            if (output.CorrectiveAction.EquipmentOrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.EquipmentOrganizationUnitId);
                output.OrganizationUnitDisplayName2 = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

            if (output.CorrectiveAction.HRUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.HRUserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            if (output.CorrectiveAction.NCOrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.NCOrganizationUnitId);
                output.OrganizationUnitDisplayName3 = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

            if (output.CorrectiveAction.ReassignUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReassignUserId);
                output.UserName2 = _lookupUser?.Name?.ToString();
            }

            if (output.CorrectiveAction.CorrectionAssignedTo != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectionAssignedTo);
                output.UserName3 = _lookupUser?.Name?.ToString();
            }

            if (output.CorrectiveAction.CorrectionVerificationUserID != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectionVerificationUserID);
                output.UserName4 = _lookupUser?.Name?.ToString();
            }

            if (output.CorrectiveAction.InvestigationUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.InvestigationUserId);
                output.UserName5 = _lookupUser?.Name?.ToString();
            }

            if (output.CorrectiveAction.ReviewAndApproveUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReviewAndApproveUserId);
                output.UserName6 = _lookupUser?.Name?.ToString();
            }

            if (output.CorrectiveAction.CorrectiveUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectiveUserId);
                output.UserName7 = _lookupUser?.Name?.ToString();
            }

            if (output.CorrectiveAction.ReviewAndVerificationUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReviewAndVerificationUserId);
                output.UserName8 = _lookupUser?.Name?.ToString();
            }
            
            if (output.CorrectiveAction.CorrectionActionTakekById != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectionActionTakekById);
                output.UserName9 = _lookupUser?.Name?.ToString();
            }

            if (output.CorrectiveAction.ReviewAndVerficationUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReviewAndVerficationUserId);
                output.UserName10 = _lookupUser?.Name?.ToString();
            }

            if (output.CorrectiveAction.ReviewAndApprovedById != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReviewAndApprovedById);
                output.UserName11 = _lookupUser?.FullName?.ToString();
            }

            if (output.CorrectiveAction.CorrectiveActionById != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectiveActionById);
                output.UserName12 = _lookupUser?.FullName?.ToString();
            }

            if (output.CorrectiveAction.SentbackUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.SentbackUserId);
                output.UserName13 = _lookupUser?.FullName?.ToString();
            }

            if (output.CorrectiveAction.ActionVerfiedUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ActionVerfiedUserId);
                output.UserName14 = _lookupUser?.FullName?.ToString();
            }
            if (output.CorrectiveAction.RCAUser != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.RCAUser);
                output.UserName19 = _lookupUser?.FullName?.ToString();
            }

            if (output.CorrectiveAction.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.OrganizationUnitId);
                output.OrganizationUnitDisplayName4 = _lookupOrganizationUnit?.DisplayName?.ToString();
            }
            var alluser = await _lookup_userRepository.GetAllListAsync();

            if (output.CorrectiveAction.CorrectionActionTakekBy != null)
            {
                try
                {
                    var correctionActionTakekBy = output.CorrectiveAction.CorrectionActionTakekBy.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
                    var catakenByUsersName = alluser.Where(u => correctionActionTakekBy.Contains((long)u.Id)).Select(u => u.FullName).Where(name => !string.IsNullOrEmpty(name));
                    output.UserName15TakekBy = string.Join(", ", catakenByUsersName);
                }
                catch (Exception ex)
                {
                    var error = ex.Message.ToString();
                }

            }
            if (output.CorrectiveAction.ActionVerfiedUsers != null)
            {
                try
                {
                    var actionVerfiedUsers = output.CorrectiveAction.ActionVerfiedUsers.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
                    var actionVerfiedUsersName = alluser.Where(u => actionVerfiedUsers.Contains((long)u.Id)).Select(u => u.FullName).Where(name => !string.IsNullOrEmpty(name));
                    output.UserName16ActionVerificationUsers = string.Join(", ", actionVerfiedUsersName);
                }
                catch (Exception ex)
                {
                    var error = ex.Message.ToString();
                }

            }
            if (output.CorrectiveAction.ChangesCommunicated != null)
            {
                try
                {
                    var changesCommunicatedUsers = output.CorrectiveAction.ChangesCommunicated.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
                    var changesCommunicatedUsersName = alluser.Where(u => changesCommunicatedUsers.Contains((long)u.Id)).Select(u => u.FullName).Where(name => !string.IsNullOrEmpty(name));
                    output.UserName17changesCommunicatedUsers = string.Join(", ", changesCommunicatedUsersName);
                }
                catch (Exception ex)
                {
                    var error = ex.Message.ToString();
                }

            }
            if (output.CorrectiveAction.RCAUsers != null)
            {
                try
                {
                    var rcaUsers = output.CorrectiveAction.RCAUsers.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
                    var rcaUsersName = alluser.Where(u => rcaUsers.Contains((long)u.Id)).Select(u => u.FullName).Where(name => !string.IsNullOrEmpty(name));
                    output.UserName18rcaUsers = string.Join(", ", rcaUsersName);

                }
                catch (Exception ex)
                {
                    var error = ex.Message.ToString();
                }

            }
            if (output.CorrectiveAction.ReviewAndVerficationUsers != null)
            {
                try
                {
                    var rvUsers = output.CorrectiveAction.ReviewAndVerficationUsers.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
                    var rvUsersName = alluser.Where(u => rvUsers.Contains((long)u.Id)).Select(u => u.FullName).Where(name => !string.IsNullOrEmpty(name));
                    output.UserName20rvUsers = string.Join(", ", rvUsersName);

                }
                catch (Exception ex)
                {
                    var error = ex.Message.ToString();
                }
            }
            if (output.CorrectiveAction.CorrectionActionTakenByIds != null)
            {
                try
                {
                    var caTakenByIdsUsers = output.CorrectiveAction.CorrectionActionTakenByIds.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
                    var caTakenByIdsUsersName = alluser.Where(u => caTakenByIdsUsers.Contains((long)u.Id)).Select(u => u.FullName).Where(name => !string.IsNullOrEmpty(name));
                    output.UserName21catakenByIdsUsers = string.Join(", ", caTakenByIdsUsersName);
                }
                catch (Exception ex)
                {
                    var error = ex.Message.ToString();
                }

            }
            return output;


        }
        public async Task<GetCorrectiveActionDropdownName> GetCorrectiveActionDropdownName(EntityDto input)
        {

            var correctiveAction = await _correctiveActionRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetCorrectiveActionDropdownName { CorrectiveAction = ObjectMapper.Map<CreateOrEditCorrectiveActionDto>(correctiveAction) };
            if (output.CorrectiveAction.NCSourceId != null)
            {
                var selectedNCSource = output.Source.FirstOrDefault(c => c.Value == output.CorrectiveAction.NCSourceId.ToString());
                output.NCSourceName = selectedNCSource?.Text;
            }
            if (output.CorrectiveAction.NCOrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.NCOrganizationUnitId);
                output.OrganizationUnitDisplayName3 = _lookupOrganizationUnit?.DisplayName?.ToString();
            }
            if (output.CorrectiveAction.NCCategoryId != null)
            {
                var selectedCategory = output.CategoryType.FirstOrDefault(c => c.Value == output.CorrectiveAction.NCCategoryId.ToString());
                output.CategoryName = selectedCategory?.Text;
            }
            if (output.CorrectiveAction.InternalAuditScheduleId != null)
            {
                var _lookupInternalAuditSchedule = await _lookup_internalAuditScheduleRepository.FirstOrDefaultAsync((int)output.CorrectiveAction.InternalAuditScheduleId);
                output.InternalAuditScheduleAuditPurpose = _lookupInternalAuditSchedule?.AutoCode?.ToString();
            }
            if (output.CorrectiveAction.FindingId != null)
            {
                var _lookupAuditFinding = await _auditFindingRepository.FirstOrDefaultAsync((int)output.CorrectiveAction.FindingId);
                output.AuditFinding = _lookupAuditFinding?.Finding?.ToString();
            }
            if (output.CorrectiveAction.ProductionOrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ProductionOrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

            if (output.CorrectiveAction.DocumentManagementId != null)
            {
                var _lookupDocumentManagement = await _lookup_documentManagementRepository.FirstOrDefaultAsync((int)output.CorrectiveAction.DocumentManagementId);
                output.DocumentManagementDocumentName = _lookupDocumentManagement?.DocumentName?.ToString();
            }
            if (output.CorrectiveAction.DocumentManagementId != null)
            {
                var _lookupDocumentManagement = await _lookup_documentManagementRepository.FirstOrDefaultAsync((int)output.CorrectiveAction.DocumentManagementId);
                output.DocumentManagementDocumentName = _lookupDocumentManagement?.DocumentName?.ToString();
            }

            if (output.CorrectiveAction.EquipmentOrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.EquipmentOrganizationUnitId);
                output.OrganizationUnitDisplayName2 = _lookupOrganizationUnit?.DisplayName?.ToString();
            }
            if (output.CorrectiveAction.ReassignUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReassignUserId);
                output.UserName2 = _lookupUser?.Name?.ToString();
            }

            if (output.CorrectiveAction.CorrectionAssignedTo != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectionAssignedTo);
                output.UserName3 = _lookupUser?.Name?.ToString();
            }

            if (output.CorrectiveAction.CorrectionVerificationUserID != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectionVerificationUserID);
                output.UserName4 = _lookupUser?.Name?.ToString();
            }

            if (output.CorrectiveAction.InvestigationUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.InvestigationUserId);
                output.UserName5 = _lookupUser?.Name?.ToString();
            }

            if (output.CorrectiveAction.ReviewAndApproveUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReviewAndApproveUserId);
                output.UserName6 = _lookupUser?.Name?.ToString();
            }

            if (output.CorrectiveAction.CorrectiveUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectiveUserId);
                output.UserName7 = _lookupUser?.Name?.ToString();
            }

            if (output.CorrectiveAction.ReviewAndVerificationUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReviewAndVerificationUserId);
                output.UserName8 = _lookupUser?.Name?.ToString();
            }

            if (output.CorrectiveAction.CorrectionActionTakekById != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectionActionTakekById);
                output.UserName9 = _lookupUser?.Name?.ToString();
            }

            if (output.CorrectiveAction.ReviewAndVerficationUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReviewAndVerficationUserId);
                output.UserName10 = _lookupUser?.Name?.ToString();
            }

            if (output.CorrectiveAction.ReviewAndApprovedById != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ReviewAndApprovedById);
                output.UserName11 = _lookupUser?.Name?.ToString();
            }

            if (output.CorrectiveAction.CorrectiveActionById != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.CorrectiveActionById);
                output.UserName12 = _lookupUser?.Name?.ToString();
            }

            if (output.CorrectiveAction.SentbackUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.SentbackUserId);
                output.UserName13 = _lookupUser?.Name?.ToString();
            }

            if (output.CorrectiveAction.ActionVerfiedUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ActionVerfiedUserId);
                output.UserName14 = _lookupUser?.Name?.ToString();
            }
            if (output.CorrectiveAction.InternalAuditScheduleId != null)
            {
                var _lookupInternalAuditSchedule = await _lookup_internalAuditScheduleRepository.FirstOrDefaultAsync((int)output.CorrectiveAction.InternalAuditScheduleId);
                output.InternalAuditScheduleAuditPurpose = _lookupInternalAuditSchedule?.AutoCode?.ToString();
            }

            if (output.CorrectiveAction.ProductionOrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.ProductionOrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

            if (output.CorrectiveAction.DocumentManagementId != null)
            {
                var _lookupDocumentManagement = await _lookup_documentManagementRepository.FirstOrDefaultAsync((int)output.CorrectiveAction.DocumentManagementId);
                output.DocumentManagementDocumentName = _lookupDocumentManagement?.DocumentName?.ToString();
            }

            if (output.CorrectiveAction.EquipmentOrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.CorrectiveAction.EquipmentOrganizationUnitId);
                output.OrganizationUnitDisplayName2 = _lookupOrganizationUnit?.DisplayName?.ToString();
            }
            if (output.CorrectiveAction.CorrectionVerificationDuration != null)
            {
                var selectedDuration = output.Duration.FirstOrDefault(c => c.Value == output.CorrectiveAction.CorrectionVerificationDuration.ToString());
                output.CVDurationName = selectedDuration?.Text;
            }
            if (output.CorrectiveAction.CorrectionVerificationFrequency != null)
            {
                var selectedFrequency = output.Frequency.FirstOrDefault(c => c.Value == output.CorrectiveAction.CorrectionVerificationFrequency.ToString());
                output.CVFrequencyName = selectedFrequency?.Text;
            }
            if (output.CorrectiveAction.ReviewApprovalDuration != null)
            {
                var selectedReviewApprovalDuration = output.Frequency.FirstOrDefault(c => c.Value == output.CorrectiveAction.ReviewApprovalDuration.ToString());
                output.ReviewApprovalDurationName = selectedReviewApprovalDuration?.Text;
            }
            if (output.CorrectiveAction.ReviewApprovalFrequency != null)
            {
                var selectedReviewApprovalFrequency = output.Frequency.FirstOrDefault(c => c.Value == output.CorrectiveAction.ReviewApprovalFrequency.ToString());
                output.ReviewApprovalFrequencyName = selectedReviewApprovalFrequency?.Text;
            }
            if (output.CorrectiveAction.CorrectiveDuration != null)
            {
                var selectedCorrectiveDuration = output.Duration.FirstOrDefault(c => c.Value == output.CorrectiveAction.CorrectiveDuration.ToString());
                output.CorrectiveDurationName = selectedCorrectiveDuration?.Text;
            }
            if (output.CorrectiveAction.CorrectiveFrequency != null)
            {
                var selectedCorrectiveFrequency = output.Frequency.FirstOrDefault(c => c.Value == output.CorrectiveAction.CorrectiveFrequency.ToString());
                output.CorrectiveFrequencyName = selectedCorrectiveFrequency?.Text;
            }
            if (output.CorrectiveAction.ReviewVerificationDuration != null)
            {
                var selectedReviewVerificationDuration = output.Duration.FirstOrDefault(c => c.Value == output.CorrectiveAction.ReviewVerificationDuration.ToString());
                output.ReviewVerificationDurationName = selectedReviewVerificationDuration?.Text;
            }
           
            if (output.CorrectiveAction.ReviewVerificationFrequency != null)
            {
                var selectedReviewVerificationFrequency = output.Frequency.FirstOrDefault(c => c.Value == output.CorrectiveAction.ReviewVerificationFrequency.ToString());
                output.ReviewVerificationFrequencyName = selectedReviewVerificationFrequency?.Text;
            }
            if (output.CorrectiveAction.RCAMethod != null)
            {
                var selectedRCAMethod = output.Method.FirstOrDefault(c => c.Value == output.CorrectiveAction.RCAMethod.ToString());
                output.RCAMethodName = selectedRCAMethod?.Text;
            }
            if (output.CorrectiveAction.CorrectiveActionId != null)
            {
                var selectedCorrectiveAction = output.Implementation.FirstOrDefault(c => c.Value == output.CorrectiveAction.CorrectiveActionId.ToString());
                output.CorrectiveActionName = selectedCorrectiveAction?.Text;
            }
            var alluser = await _lookup_userRepository.GetAllListAsync();

            if (output.CorrectiveAction.CorrectionActionTakekBy != null)
            {
                try
                {
                    var correctionActionTakekBy = output.CorrectiveAction.CorrectionActionTakekBy.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
                    var catakenByUsersName = alluser.Where(u => correctionActionTakekBy.Contains((long)u.Id)).Select(u => u.FullName).Where(name => !string.IsNullOrEmpty(name));
                    output.UserName15TakekBy = string.Join(", ", catakenByUsersName);
                }
                catch (Exception ex)
                {
                    var error = ex.Message.ToString();
                }
              
            }
            if (output.CorrectiveAction.ActionVerfiedUsers != null)
            {
                try
                {
                    var actionVerfiedUsers = output.CorrectiveAction.ActionVerfiedUsers.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
                    var actionVerfiedUsersName = alluser.Where(u => actionVerfiedUsers.Contains((long)u.Id)).Select(u => u.FullName).Where(name => !string.IsNullOrEmpty(name));
                    output.UserName16ActionVerificationUsers = string.Join(", ", actionVerfiedUsersName);
                }
                catch (Exception ex)
                {
                    var error = ex.Message.ToString();
                }
               
            }
            if (output.CorrectiveAction.ChangesCommunicated != null)
            {
                try
                {
                    var changesCommunicatedUsers = output.CorrectiveAction.ChangesCommunicated.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
                    var changesCommunicatedUsersName = alluser.Where(u => changesCommunicatedUsers.Contains((long)u.Id)).Select(u => u.FullName).Where(name => !string.IsNullOrEmpty(name));
                    output.UserName17changesCommunicatedUsers = string.Join(", ", changesCommunicatedUsersName);
                }
                catch (Exception ex)
                {
                    var error = ex.Message.ToString();
                }
            
            }
            if (output.CorrectiveAction.RCAUsers != null)
            {
                try
                {
                    var rcaUsers = output.CorrectiveAction.RCAUsers.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
                    var rcaUsersName = alluser.Where(u => rcaUsers.Contains((long)u.Id)).Select(u => u.FullName).Where(name => !string.IsNullOrEmpty(name));
                    output.UserName18rcaUsers = string.Join(", ", rcaUsersName);

                }
                catch (Exception ex)
                {
                    var error = ex.Message.ToString();
                }
                
            }
            if (output.CorrectiveAction.ReviewAndVerficationUsers != null)
            {
                try
                {
                   var rvUsers = output.CorrectiveAction.ReviewAndVerficationUsers.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
                   var rvUsersName = alluser.Where(u => rvUsers.Contains((long)u.Id)).Select(u => u.FullName).Where(name => !string.IsNullOrEmpty(name));
                   output.UserName20rvUsers = string.Join(", ", rvUsersName);

                }
                catch (Exception ex)
                {
                    var error = ex.Message.ToString();
                }
            }
            if (output.CorrectiveAction.CorrectionActionTakenByIds != null)
            {
                try
                {
                   var caTakenByIdsUsers = output.CorrectiveAction.CorrectionActionTakenByIds.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
                   var caTakenByIdsUsersName = alluser.Where(u => caTakenByIdsUsers.Contains((long)u.Id)).Select(u => u.FullName).Where(name => !string.IsNullOrEmpty(name));
                   output.UserName21catakenByIdsUsers = string.Join(", ", caTakenByIdsUsersName);
                }
                catch (Exception ex)
                {
                    var error = ex.Message.ToString();
                }
               
            }
            if (output.CorrectiveAction.CorrectiveActionImplementedUsers != null)
            {
               try
                {
                    var caImpUsers = output.CorrectiveAction.CorrectiveActionImplementedUsers.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
                    //var users = alluser.Where(u => caImpUsers.Contains((long)u.Id)).Select(u => new { u.Id, u.FullName }).ToList();
                    //var caImpUsersName = caImpUsers.Select(id => users.FirstOrDefault(u => u.Id == id)?.FullName).Where(name => !string.IsNullOrEmpty(name));
                    //output.UserName22caImpUsers = string.Join(", ", caImpUsersName);
                    var caImpUsersName = alluser.Where(u => caImpUsers.Contains((long)u.Id)).Select(u => u.FullName).Where(name => !string.IsNullOrEmpty(name));
                    output.UserName22caImpUsers = string.Join(", ", caImpUsersName);
                }
                catch (Exception ex)
                {
                    var error = ex.Message.ToString();
                }

                //var caImpUsers = output.CorrectiveAction.CorrectiveActionImplementedUsers.Split(',').Select(item => item.Trim()).ToArray();
                //var caImpUsersName = new List<string>();

                //foreach (var caId in caImpUsers)
                //{
                //    if (int.TryParse(caId, out int caTakekBy))
                //    {
                //        var userNameTakekBy = await _lookup_userRepository.FirstOrDefaultAsync(caTakekBy);
                //        if (userNameTakekBy != null)
                //        {
                //            caImpUsersName.Add(userNameTakekBy.FullName.ToString());
                //        }
                //    }
                //}
                //output.UserName22caImpUsers = string.Join(", ", caImpUsersName);
            }
            return output;

        }

        public async Task<CreateOrEditCorrectiveActionDto> GetCorrectiveAction(int id)
        {
            var correctiveAction = await _correctiveActionRepository.FirstOrDefaultAsync(x => x.Id == id);
            return ObjectMapper.Map<CreateOrEditCorrectiveActionDto>(correctiveAction);
        }
        public async Task<List<CorrectiveActionFinding>> GetExistingFinding(int id)
        {
            return await _correctiveActionRepository.GetAll().Where(c => c.InternalAuditScheduleId == id)
                .Select(user => new CorrectiveActionFinding
                {
                    FindingId = user.FindingId
                }).ToListAsync();
        }

    }
}