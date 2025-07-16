using GRC.CAR;
using GRC.InternalAudit;
using Abp.Organizations;
using GRC.DocumentControl;
using GRC.Authorization.Users;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.CAR
{
	[Table("CorrectiveActions")]
    public class CorrectiveAction : FullAuditedEntity , IMayHaveTenant, IMayHaveOrganizationUnit
	{
			public int? TenantId { get; set; }
        public int? LocationId { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public virtual string AutoCode { get; set; }
        public virtual int? NCCategoryId { get; set; }
		
		public virtual string CustomerName { get; set; }
		
		public virtual int? CustomerId { get; set; }
		
		public virtual string CustomerRepresentative { get; set; }
		public int? FindingId { get; set; }

		public virtual string CustomerContact { get; set; }
		
		public virtual string CustomerEmail { get; set; }
		
		public virtual string ProcessDescription { get; set; }
		
		public virtual string ProcessLocation { get; set; }
		
		public virtual string ProductDescription { get; set; }
		
		public virtual string BatchNo { get; set; }
		
		public virtual DateTime? ProductionDate { get; set; }
		
		public virtual string DesignDescription { get; set; }
		
		public virtual string DesignFileNo { get; set; }
		
		public virtual string CurrentVersion { get; set; }
		
		public virtual string ServiceDescription { get; set; }
		
		public virtual string ServiceLocation { get; set; }
		
		public virtual string ServiceCustomer { get; set; }
		
		public virtual DateTime? DateOfService { get; set; }
		
		public virtual string FieldStaff { get; set; }
		
		public virtual string LegalIssue { get; set; }
		
		public virtual string ExternalAuthority { get; set; }
		
		public virtual string Jurisdiction { get; set; }
		
		public virtual string CaseId { get; set; }
		
		public virtual string SupplierName { get; set; }
		
		public virtual int? SupplierId { get; set; }
		
		public virtual string SupplierContact { get; set; }
		
		public virtual string SupplierLocation { get; set; }
		
		public virtual string POId { get; set; }
		
		public virtual DateTime? DateofProduct { get; set; }
		
		public virtual string EquipmentName { get; set; }
		
		public virtual string EquipmentId { get; set; }
		
		public virtual string EquipmentLocation { get; set; }
		
		public virtual int? EquipmentIssueType { get; set; }
		
		public virtual int? HSEIssueType { get; set; }
		
		public virtual int? HSEIssueSubType { get; set; }
		
		public virtual int? EquipmentType { get; set; }
		
		public virtual string SupplierEmail { get; set; }
		
		public virtual string NCSubject { get; set; }
		
		public virtual string NCDescription { get; set; }
		
		public virtual string NCSignature { get; set; }

		public virtual int? Status { get; set; }
		public virtual string StatusName { get; set; }


		public virtual int? IsAccepted { get; set; }
		
		public virtual string IsAcceptedReason { get; set; }
		
		public virtual bool IsReassign { get; set; }
		
		public virtual string MRSignature { get; set; }
		
		public virtual DateTime? CorrectionDueDate { get; set; }
		
		public virtual int? CorrectionStatus { get; set; }
		
		public virtual DateTime? CorrectionVerificationDueDate { get; set; }
		
		public virtual int? CorrectionVerificationStatus { get; set; }
		
		public virtual DateTime? InvestigationDueDate { get; set; }
		
		public virtual int? InvestigationStatus { get; set; }
		
		public virtual DateTime? ReviewAndApproveDate { get; set; }
		
		public virtual int? ReviewAndApproveStatus { get; set; }
		
		public virtual DateTime? CorrectiveDate { get; set; }
		
		public virtual int? CorrectiveStatus { get; set; }
		
		public virtual DateTime? ReviewAndVerificationDate { get; set; }
		
		public virtual int? ReviewAndVerificationStatus { get; set; }
		
		public virtual string CorrectionDescription { get; set; }
		
		public virtual DateTime? CorrectionImplementationDate { get; set; }
		
		public virtual string CorrectionSingature { get; set; }
		
		public virtual string ReviewAndVerficationDescription { get; set; }
		
		public virtual DateTime? ReviewAndVerficationDate { get; set; }
        public virtual DateTime? ReviewAndVerficationLastModifiedDate { get; set; }

        public int? IsReviewAndVerfication { get; set; }

        public virtual string ReviewAndVerficationSignature { get; set; }
		
		public virtual string InvestigationDescription { get; set; }
		
		public virtual int? RCAMethod { get; set; }
		
		public virtual bool IsConclusion { get; set; }
		
		public virtual string ConclusionReason { get; set; }
		
		public virtual string CorrectiveDescription { get; set; }
		
		public virtual int? IsProposedRequired { get; set; }
		public virtual int? IsProposedValid { get; set; }
		public virtual int? IsProposedCorrectionActionValid { get; set; }
		public virtual string ProposedCorrectionActionValid { get; set; }
		public int? FiveId { get; set; }


		public int? IsApproved { get; set; }

		public virtual long? RCAUser { get; set; }
		
		public virtual DateTime? RCADate { get; set; }
        public virtual DateTime? RCALastModifeidDate { get; set; }
        public virtual string RCAUsers { get; set; }

        public virtual string RCASignature { get; set; }
		
		public virtual bool IsReviewAndApproved { get; set; }
		
		public virtual string ReviewAndApprovedSignature { get; set; }
		
		public virtual int? CorrectiveActionId { get; set; }
		
		public virtual string CorrectiveActionComments { get; set; }

		public virtual string PossibleCauseDescription { get; set; }

		public virtual string CorrectiveActionSignature { get; set; }
		
		public virtual DateTime? CorrectiveActionDate { get; set; }
        public virtual DateTime? CorrectiveActionModifiedDate { get; set; }
        public virtual long? CorrectiveActionImplementedBy { get; set; }
        public virtual DateTime? ReviewAndApprovedDate{ get; set; }

        public virtual string CorrectiveActionImplementedUsers { get; set; }

        public virtual bool IsRequired { get; set; }
		
		public virtual bool IsConcerned { get; set; }
		
		public virtual bool IsNotified { get; set; }

		public virtual int? IsEffective { get; set; }

		public virtual string ActionSignature { get; set; }
		

		public virtual int? NCSourceId { get; set; }
        public virtual int? MasterRecordId { get; set; }
        public virtual int? ModuleId { get; set; }

        public virtual string ReferenceCode { get; set; }

        public virtual int? InternalAuditScheduleId { get; set; }
		
        [ForeignKey("InternalAuditScheduleId")]
		public InternalAuditSchedule InternalAuditScheduleFk { get; set; }
		
		public virtual long? ProductionOrganizationUnitId { get; set; }
		
        [ForeignKey("ProductionOrganizationUnitId")]
		public OrganizationUnit ProductionOrganizationUnitFk { get; set; }
		
		public virtual int? DocumentManagementId { get; set; }
		
        [ForeignKey("DocumentManagementId")]
		public GRC.DocumentControl.DocumentManagement DocumentManagementFk { get; set; }
		
		public virtual long? EquipmentOrganizationUnitId { get; set; }
		
        [ForeignKey("EquipmentOrganizationUnitId")]
		public OrganizationUnit EquipmentOrganizationUnitFk { get; set; }
		
		public virtual long? HRUserId { get; set; }
		
        [ForeignKey("HRUserId")]
		public User HRUserFk { get; set; }
		
		public virtual long? NCOrganizationUnitId { get; set; }
		
        [ForeignKey("NCOrganizationUnitId")]
		public OrganizationUnit NCOrganizationUnitFk { get; set; }
		
		public virtual long? ReassignUserId { get; set; }
		
        [ForeignKey("ReassignUserId")]
		public User ReassignUserFk { get; set; }
		
		/// <summary>
		/// JSON string containing reassignment history with userId, datetime, and reason for each reassignment
		/// </summary>
		public virtual string ReassignmentHistory { get; set; }
		
		/// <summary>
		/// JSON string containing containment verification history with userId, datetime, and decision for each verification
		/// </summary>
		public virtual string ContainmentVerificationHistory { get; set; }
		
		/// <summary>
		/// JSON string containing proposed action approval history with userId, datetime, and decision for each approval
		/// </summary>
		public virtual string ProposedActionApprovalHistory { get; set; }
		
		public virtual long? CorrectionAssignedTo { get; set; }
		
        [ForeignKey("CorrectionAssignedTo")]
		public User CorrectionAssignedToFk { get; set; }
		
		public virtual long? CorrectionVerificationUserID { get; set; }
		
        [ForeignKey("CorrectionVerificationUserID")]
		public User CorrectionVerificationUserFk { get; set; }
		
		public virtual long? InvestigationUserId { get; set; }
		
        [ForeignKey("InvestigationUserId")]
		public User InvestigationUserFk { get; set; }
		
		public virtual long? ReviewAndApproveUserId { get; set; }
        public virtual string ReviewAndApproveUser { get; set; }


        [ForeignKey("ReviewAndApproveUserId")]
		public User ReviewAndApproveUserFk { get; set; }
		
		public virtual long? CorrectiveUserId { get; set; }
		
        [ForeignKey("CorrectiveUserId")]
		public User CorrectiveUserFk { get; set; }
		
		public virtual long? ReviewAndVerificationUserId { get; set; }
		
        [ForeignKey("ReviewAndVerificationUserId")]
		public User ReviewAndVerificationUserFk { get; set; }
		
		public virtual long? CorrectionActionTakekById { get; set; }
        public virtual string CorrectionActionTakekBy { get; set; }
        public virtual DateTime? CorrectionActionTakekByLastModifiedTime { get; set; }


        [ForeignKey("CorrectionActionTakekById")]
		public User CorrectionActionTakekByFk { get; set; }
        
                    public virtual long? MRId { get; set; }

        public virtual long? ReviewAndVerficationUserId { get; set; }
        public virtual string ReviewAndVerficationUsers { get; set; }


        [ForeignKey("ReviewAndVerficationUserId")]
		public User ReviewAndVerficationUserFk { get; set; }
		
		public virtual long? ReviewAndApprovedById { get; set; }
        public virtual String ReviewAndApprovedBy { get; set; }

        public virtual string ReviewAndApprovedDescription { get; set; }
        public virtual DateTime? ReviewAndApprovedLastModifiedTime { get; set; }


        [ForeignKey("ReviewAndApprovedById")]
		public User ReviewAndApprovedByFk { get; set; }
		
		public virtual long? CorrectiveActionById { get; set; }
		
        [ForeignKey("CorrectiveActionById")]
		public User CorrectiveActionByFk { get; set; }
		
		public virtual long? SentbackUserId { get; set; }
		
        [ForeignKey("SentbackUserId")]
		public User SentbackUserFk { get; set; }
		
		public virtual long? ActionVerfiedUserId { get; set; }
        public virtual string ActionVerfiedUsers { get; set; }
        public virtual DateTime? ActionVerfiedDate{ get; set; }
        public virtual DateTime? ActionVerfiedLastModifiedDate { get; set; }
        public virtual DateTime? ImplementationModifiedDate { get; set; }

        public virtual string ActionVerfiedDescription { get; set; }

        public virtual string ChangesCommunicated { get; set; }
        [ForeignKey("ActionVerfiedUserId")]
		public User ActionVerfiedUserFk { get; set; }
		
		public virtual long? OrganizationUnitId { get; set; }
		
        [ForeignKey("OrganizationUnitId")]
		public OrganizationUnit OrganizationUnitFk { get; set; }

        public virtual string CorrectionActionTakenByIds { get; set; }

        public int? CorrectionVerificationDuration { get; set; }

        public virtual int? CorrectionVerificationFrequency { get; set; }


        public int? ReviewApprovalDuration { get; set; }

        public virtual int? ReviewApprovalFrequency { get; set; }


        public int? CorrectiveDuration { get; set; }

        public virtual int? CorrectiveFrequency { get; set; }


        public int? ReviewVerificationDuration { get; set; }

        public virtual int? ReviewVerificationFrequency { get; set; }

    }
}