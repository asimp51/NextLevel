
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.CAR.Dtos
{
    public class CreateOrEditCorrectiveActionDto : AuditedEntityDto<int?>
    {
        public string AutoCode { get; set; }
        public int? NCCategoryId { get; set; }
		public string PossibleCauseDescription { get; set; }

		public long? MRId { get; set; }
        public bool IsMR { get; set; }

        public string CARCode { get; set; }

		public int? FiveId { get; set; }
		

		public string CustomerName { get; set; }

		public virtual int? Status { get; set; }
		public virtual string StatusName { get; set; }

		public int? CustomerId { get; set; }
		
		
		public string CustomerRepresentative { get; set; }
		
		
		public string CustomerContact { get; set; }
		
		
		public string CustomerEmail { get; set; }
		
		
		public string ProcessDescription { get; set; }
		
		
		public string ProcessLocation { get; set; }
		
		
		public string ProductDescription { get; set; }
		
		
		public string BatchNo { get; set; }
		
		
		public DateTime? ProductionDate { get; set; }
		
		
		public string DesignDescription { get; set; }
		
		
		public string DesignFileNo { get; set; }
		
		
		public string CurrentVersion { get; set; }
		
		
		public string ServiceDescription { get; set; }
		
		
		public string ServiceLocation { get; set; }
		
		
		public string ServiceCustomer { get; set; }
		
		
		public DateTime? DateOfService { get; set; }
		
		
		public string FieldStaff { get; set; }
		
		
		public string LegalIssue { get; set; }
		
		
		public string ExternalAuthority { get; set; }
		
		
		public string Jurisdiction { get; set; }
		
		
		public string CaseId { get; set; }
		
		
		public string SupplierName { get; set; }
		
		
		public int? SupplierId { get; set; }
		
		
		public string SupplierContact { get; set; }
		
		
		public string SupplierLocation { get; set; }
		
		
		public string POId { get; set; }
		
		
		public DateTime? DateofProduct { get; set; }
		
		
		public string EquipmentName { get; set; }
		
		
		public string EquipmentId { get; set; }
		
		
		public string EquipmentLocation { get; set; }
		
		
		public int? EquipmentIssueType { get; set; }
		
		
		public int? HSEIssueType { get; set; }
		
		
		public int? HSEIssueSubType { get; set; }
		
		
		public int? EquipmentType { get; set; }
		
		
		public string SupplierEmail { get; set; }
		
		
		public string NCSubject { get; set; }
		
		
		public string NCDescription { get; set; }
		
		
		public string NCSignature { get; set; }
		
		
		public int? IsAccepted { get; set; }
		
		
		public string IsAcceptedReason { get; set; }
		
		
		public bool IsReassign { get; set; }
		
		
		public string MRSignature { get; set; }
		
		
		public DateTime? CorrectionDueDate { get; set; }
		
		
		public int? CorrectionStatus { get; set; }
		
		
		public DateTime? CorrectionVerificationDueDate { get; set; }
		
		
		public int? CorrectionVerificationStatus { get; set; }
		
		
		public DateTime? InvestigationDueDate { get; set; }
		
		
		public int? InvestigationStatus { get; set; }
		
		
		public DateTime? ReviewAndApproveDate { get; set; }
		
		
		public int? ReviewAndApproveStatus { get; set; }
		
		
		public DateTime? CorrectiveDate { get; set; }
		
		
		public int? CorrectiveStatus { get; set; }
		
		
		public DateTime? ReviewAndVerificationDate { get; set; }
		
		
		public int? ReviewAndVerificationStatus { get; set; }
		
		
		public string CorrectionDescription { get; set; }
		
		
		public DateTime? CorrectionImplementationDate { get; set; }
		
		
		public string CorrectionSingature { get; set; }
		
		
		public string ReviewAndVerficationDescription { get; set; }
		
		
		public DateTime? ReviewAndVerficationDate { get; set; }
		
		
		public string ReviewAndVerficationSignature { get; set; }
		
		
		public string InvestigationDescription { get; set; }
		
		
		public int? RCAMethod { get; set; }
		
		
		public int? IsConclusion { get; set; }
		
		
		public string ConclusionReason { get; set; }
		
		
		public string CorrectiveDescription { get; set; }
		
		
		public int? IsProposedRequired { get; set; }
		public int? IsProposedValid{ get; set; }
		public int? IsProposedCorrectionActionValid { get; set; }


		public int? StaffSelection { get; set; }
		
		
		public DateTime? RCADate { get; set; }
		
		
		public string RCASignature { get; set; }
		
		
		public int? IsReviewAndApproved { get; set; }
		
		
		public string ReviewAndApprovedSignature { get; set; }
		
		
		public int? CorrectiveActionId { get; set; }
		
		
		public string CorrectiveActionComments { get; set; }
		
		
		public string CorrectiveActionSignature { get; set; }
		
		
		public DateTime? CorrectiveActionDate { get; set; }
		
		
		public bool IsRequired { get; set; }
		
		
		public bool IsConcerned { get; set; }
		
		
		public bool IsNotified { get; set; }
		
		
		public int? IsEffective { get; set; }
		public int? IsApproved { get; set; }


		public string ActionSignature { get; set; }
		
		
		 public int? NCSourceId { get; set; }
		 
		 		 public int? InternalAuditScheduleId { get; set; }
		public int? FindingId { get; set; }

		public long? ProductionOrganizationUnitId { get; set; }
		 
		 		 public int? DocumentManagementId { get; set; }
		 
		 		 public long? EquipmentOrganizationUnitId { get; set; }
		 
		 		 public long? HRUserId { get; set; }
		 
		 		 public long? NCOrganizationUnitId { get; set; }
		 
		 		 public long? ReassignUserId { get; set; }
		 
		 		 public long? CorrectionAssignedTo { get; set; }
		 
		 		 public long? CorrectionVerificationUserID { get; set; }
		 
		 		 public long? InvestigationUserId { get; set; }
		 
		 		 public long? ReviewAndApproveUserId { get; set; }
		 
		 		 public long? CorrectiveUserId { get; set; }
		 
		 		 public long? ReviewAndVerificationUserId { get; set; }
		 
		 		 public long? CorrectionActionTakekById { get; set; }
		 
		 		 public long? ReviewAndVerficationUserId { get; set; }
		 
		 		 public long? ReviewAndApprovedById { get; set; }
		 
		 		 public long? CorrectiveActionById { get; set; }
        public  string ReviewAndVerficationUsers { get; set; }
        public long[] ReviewAndVerficationUserList { get; set; }

        public long? SentbackUserId { get; set; }
		 
		 		 public long? ActionVerfiedUserId { get; set; }
		 
		 		 public long? OrganizationUnitId { get; set; }
        public virtual int? MasterRecordId { get; set; }
        public virtual int? ModuleId { get; set; }

        public virtual string ReferenceCode { get; set; }

        public virtual DateTime? ReviewAndVerficationLastModifiedDate { get; set; }

        public int? IsReviewAndVerfication { get; set; }

       
        public virtual string ProposedCorrectionActionValid { get; set; }
        
        public virtual DateTime? CorrectiveActionModifiedDate { get; set; }
        public virtual long? CorrectiveActionImplementedBy { get; set; }

        public virtual string CorrectiveActionImplementedUsers { get; set; }

        public virtual long[] CorrectiveActionImplementedUserList { get; set; }

        public virtual string CorrectionActionTakekBy { get; set; }
        public long[] CorrectionActionTakekByList { get; set; }

        public virtual DateTime? CorrectionActionTakekByLastModifiedTime { get; set; }

        public virtual long? RCAUser { get; set; }
        public virtual long[] RCAUserList { get; set; }

        public virtual DateTime? RCALastModifeidDate { get; set; }
        public virtual string RCAUsers { get; set; }
        public virtual DateTime? ReviewAndApprovedDate { get; set; }

        public virtual DateTime? ActionVerfiedDate { get; set; }
        public virtual DateTime? ActionVerfiedLastModifiedDate { get; set; }

        public long[] ReviewAndVerficationUsersList { get; set; }
        public long[] ReviewAndApprovedByList { get; set; }

        public virtual String ReviewAndApprovedBy { get; set; }

        public virtual string ReviewAndApprovedDescription { get; set; }
        public virtual DateTime? ReviewAndApprovedLastModifiedTime { get; set; }
        public virtual DateTime? ImplementationModifiedDate { get; set; }



        public virtual string ActionVerfiedUsers { get; set; }
        public long[] ActionVerfiedUsersList { get; set; }

        public virtual string ChangesCommunicated { get; set; }
        public long[] ChangesCommunicatedList { get; set; }
        public virtual string ActionVerfiedDescription { get; set; }
        public virtual string CorrectionActionTakenByIds { get; set; }
        public int? CorrectionVerificationDuration { get; set; }

        public virtual int? CorrectionVerificationFrequency { get; set; }


        public int? ReviewApprovalDuration { get; set; }

        public virtual int? ReviewApprovalFrequency { get; set; }


        public int? CorrectiveDuration { get; set; }

        public virtual int? CorrectiveFrequency { get; set; }


        public int? ReviewVerificationDuration { get; set; }

        public virtual int? ReviewVerificationFrequency { get; set; }
        
        public virtual string ContainmentVerificationHistory { get; set; }
        
        public virtual string ProposedActionApprovalHistory { get; set; }
        

                    public virtual string ReassignmentHistory { get; set; }

    }


    public class PossibleCausesList 
	{

			
		public string Cause { get; set; }


		
	}

}