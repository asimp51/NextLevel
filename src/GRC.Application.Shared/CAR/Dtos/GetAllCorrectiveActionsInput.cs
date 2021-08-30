using Abp.Application.Services.Dto;
using System;

namespace GRC.CAR.Dtos
{
    public class GetAllCorrectiveActionsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxNCCategoryIdFilter { get; set; }
		public int? MinNCCategoryIdFilter { get; set; }

		public string CustomerNameFilter { get; set; }

		public int? MaxCustomerIdFilter { get; set; }
		public int? MinCustomerIdFilter { get; set; }

		public string CustomerRepresentativeFilter { get; set; }

		public string CustomerContactFilter { get; set; }

		public string CustomerEmailFilter { get; set; }

		public string ProcessDescriptionFilter { get; set; }

		public string ProcessLocationFilter { get; set; }

		public string ProductDescriptionFilter { get; set; }

		public string BatchNoFilter { get; set; }

		public DateTime? MaxProductionDateFilter { get; set; }
		public DateTime? MinProductionDateFilter { get; set; }

		public string DesignDescriptionFilter { get; set; }

		public string DesignFileNoFilter { get; set; }

		public string CurrentVersionFilter { get; set; }

		public string ServiceDescriptionFilter { get; set; }

		public string ServiceLocationFilter { get; set; }

		public string ServiceCustomerFilter { get; set; }

		public DateTime? MaxDateOfServiceFilter { get; set; }
		public DateTime? MinDateOfServiceFilter { get; set; }

		public string FieldStaffFilter { get; set; }

		public string LegalIssueFilter { get; set; }

		public string ExternalAuthorityFilter { get; set; }

		public string JurisdictionFilter { get; set; }

		public string CaseIdFilter { get; set; }

		public string SupplierNameFilter { get; set; }

		public int? MaxSupplierIdFilter { get; set; }
		public int? MinSupplierIdFilter { get; set; }

		public string SupplierContactFilter { get; set; }

		public string SupplierLocationFilter { get; set; }

		public string POIdFilter { get; set; }

		public DateTime? MaxDateofProductFilter { get; set; }
		public DateTime? MinDateofProductFilter { get; set; }

		public string EquipmentNameFilter { get; set; }

		public string EquipmentIdFilter { get; set; }

		public string EquipmentLocationFilter { get; set; }

		public int? MaxEquipmentIssueTypeFilter { get; set; }
		public int? MinEquipmentIssueTypeFilter { get; set; }

		public int? MaxHSEIssueTypeFilter { get; set; }
		public int? MinHSEIssueTypeFilter { get; set; }

		public int? MaxHSEIssueSubTypeFilter { get; set; }
		public int? MinHSEIssueSubTypeFilter { get; set; }

		public int? MaxEquipmentTypeFilter { get; set; }
		public int? MinEquipmentTypeFilter { get; set; }

		public string SupplierEmailFilter { get; set; }

		public string NCSubjectFilter { get; set; }

		public string NCDescriptionFilter { get; set; }

		public string NCSignatureFilter { get; set; }

		public int IsAcceptedFilter { get; set; }

		public string IsAcceptedReasonFilter { get; set; }

		public int IsReassignFilter { get; set; }

		public string MRSignatureFilter { get; set; }

		public DateTime? MaxCorrectionDueDateFilter { get; set; }
		public DateTime? MinCorrectionDueDateFilter { get; set; }

		public int? MaxCorrectionStatusFilter { get; set; }
		public int? MinCorrectionStatusFilter { get; set; }

		public DateTime? MaxCorrectionVerificationDueDateFilter { get; set; }
		public DateTime? MinCorrectionVerificationDueDateFilter { get; set; }

		public int? MaxCorrectionVerificationStatusFilter { get; set; }
		public int? MinCorrectionVerificationStatusFilter { get; set; }

		public DateTime? MaxInvestigationDueDateFilter { get; set; }
		public DateTime? MinInvestigationDueDateFilter { get; set; }

		public int? MaxInvestigationStatusFilter { get; set; }
		public int? MinInvestigationStatusFilter { get; set; }

		public DateTime? MaxReviewAndApproveDateFilter { get; set; }
		public DateTime? MinReviewAndApproveDateFilter { get; set; }

		public int? MaxReviewAndApproveStatusFilter { get; set; }
		public int? MinReviewAndApproveStatusFilter { get; set; }

		public DateTime? MaxCorrectiveDateFilter { get; set; }
		public DateTime? MinCorrectiveDateFilter { get; set; }

		public int? MaxCorrectiveStatusFilter { get; set; }
		public int? MinCorrectiveStatusFilter { get; set; }

		public DateTime? MaxReviewAndVerificationDateFilter { get; set; }
		public DateTime? MinReviewAndVerificationDateFilter { get; set; }

		public int? MaxReviewAndVerificationStatusFilter { get; set; }
		public int? MinReviewAndVerificationStatusFilter { get; set; }

		public string CorrectionDescriptionFilter { get; set; }

		public DateTime? MaxCorrectionImplementationDateFilter { get; set; }
		public DateTime? MinCorrectionImplementationDateFilter { get; set; }

		public string CorrectionSingatureFilter { get; set; }

		public string ReviewAndVerficationDescriptionFilter { get; set; }

		public DateTime? MaxReviewAndVerficationDateFilter { get; set; }
		public DateTime? MinReviewAndVerficationDateFilter { get; set; }

		public string ReviewAndVerficationSignatureFilter { get; set; }

		public string InvestigationDescriptionFilter { get; set; }

		public int? MaxRCAMethodFilter { get; set; }
		public int? MinRCAMethodFilter { get; set; }

		public int IsConclusionFilter { get; set; }

		public string ConclusionReasonFilter { get; set; }

		public string CorrectiveDescriptionFilter { get; set; }

		public int IsProposedRequiredFilter { get; set; }

		public int? MaxStaffSelectionFilter { get; set; }
		public int? MinStaffSelectionFilter { get; set; }

		public DateTime? MaxRCADateFilter { get; set; }
		public DateTime? MinRCADateFilter { get; set; }

		public string RCASignatureFilter { get; set; }

		public int IsReviewAndApprovedFilter { get; set; }

		public string ReviewAndApprovedSignatureFilter { get; set; }

		public int? MaxCorrectiveActionIdFilter { get; set; }
		public int? MinCorrectiveActionIdFilter { get; set; }

		public string CorrectiveActionCommentsFilter { get; set; }

		public string CorrectiveActionSignatureFilter { get; set; }

		public DateTime? MaxCorrectiveActionDateFilter { get; set; }
		public DateTime? MinCorrectiveActionDateFilter { get; set; }

		public int IsRequiredFilter { get; set; }

		public int IsConcernedFilter { get; set; }

		public int IsNotifiedFilter { get; set; }

		public int IsEffectiveFilter { get; set; }

		public string ActionSignatureFilter { get; set; }


		 public string NCSourceNameFilter { get; set; }

		 		 public string InternalAuditScheduleAuditPurposeFilter { get; set; }

		 		 public string OrganizationUnitDisplayNameFilter { get; set; }

		 		 public string DocumentManagementDocumentNameFilter { get; set; }

		 		 public string OrganizationUnitDisplayName2Filter { get; set; }

		 		 public string UserNameFilter { get; set; }

		 		 public string OrganizationUnitDisplayName3Filter { get; set; }

		 		 public string UserName2Filter { get; set; }

		 		 public string UserName3Filter { get; set; }

		 		 public string UserName4Filter { get; set; }

		 		 public string UserName5Filter { get; set; }

		 		 public string UserName6Filter { get; set; }

		 		 public string UserName7Filter { get; set; }

		 		 public string UserName8Filter { get; set; }

		 		 public string UserName9Filter { get; set; }

		 		 public string UserName10Filter { get; set; }

		 		 public string UserName11Filter { get; set; }

		 		 public string UserName12Filter { get; set; }

		 		 public string UserName13Filter { get; set; }

		 		 public string UserName14Filter { get; set; }

		 		 public string OrganizationUnitDisplayName4Filter { get; set; }

		 
    }
}