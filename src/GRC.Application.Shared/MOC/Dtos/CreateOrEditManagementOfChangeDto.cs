using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using GRC.RiskManagement.Dtos;
using System.Collections.Generic;

namespace GRC.MOC.Dtos
{
    public class CreateOrEditManagementOfChangeDto : AuditedEntityDto<int?>
    {
        public int? DocumentManagementId { get; set; }

        public int? ChangeSource { get; set; }

        public int? ChangePriority { get; set; }

        public int? ChangeDuration { get; set; }

        public string Description { get; set; }

        public string AffectedStakeholders { get; set; }

        public string Reason { get; set; }

        public string Benefit { get; set; }

        public string ImpactAssessment { get; set; }

        public int? IsRisk { get; set; }

        public int? ModuleId { get; set; }

        public string ModuleName { get; set; }

        public string AutoCode { get; set; }

        public int? RecordId { get; set; }

        public int? IsApproved { get; set; }

        public string Signature { get; set; }

        public DateTime? ImplementationDate { get; set; }

        public int? ImplementationStatus { get; set; }

        public string ImplementationNotes { get; set; }

        public string PostEvaluationMethod { get; set; }

        public string PostEvaluationResult { get; set; }

        public DateTime? ImplementationClosingDate { get; set; }

        public DateTime? AprrovalDate { get; set; }

        public string ImplementeeSignature { get; set; }

        public string MOCCode { get; set; }
        public virtual int? FlowType { get; set; }

        public String Resolution { get; set; }

        public string MitigationAction { get; set; }

        public bool IsCustomer { get; set; }

        public string CustomerEmails { get; set; }

        public bool IsDocumentModified { get; set; }

        public bool IsPersonnelTrained { get; set; }

        public bool IsCustomerNotified { get; set; }

        public int? IsFormalStudy { get; set; }

        public string StudyDetails { get; set; }

        public string DocumentationUpdates { get; set; }

        public string CostDetails { get; set; }

        public int? IsFormalTraining { get; set; }

        public string TrainingDetails { get; set; }

        public string RiskAssessment { get; set; }

        public string ImplementationPlan { get; set; }

        public string ResourceRequired { get; set; }

        public string CommunicationPlan { get; set; }

        public long? AssignedToId { get; set; }

        public long? ImplementedById { get; set; }

        public long? VerifiedById { get; set; }

        // Personnel Change - User affected by the change
        public long? PersonnelUserId { get; set; }

        public int? TypeOfChangeId { get; set; }

        public long? OrganizationUnitId { get; set; }

        public int? ProcessId { get; set; }

        public int? VendorId { get; set; }

        public int? SoftwareId { get; set; }

        public int? MOCCategoryId { get; set; }

        public int? MOCSubCategoryId { get; set; }

        public int? LocationId { get; set; }

        public int? ProjectFileId { get; set; }

        public List<RiskIdentificationDto> RiskIdentification { get; set; }
        public long[] Approvers { get; set; }

       public long[] Communicated { get; set; }

        public virtual byte[] Bytes { get; set; }

        public virtual string ContentType { get; set; }

        public virtual string CommunicatedTo { get; set; }

        public virtual string FileExtension { get; set; }

        public virtual string FileName { get; set; }

        public virtual long FileSize { get; set; }

        // JSON fields for storing serialized objects
        public string ImpactItemsJson { get; set; }
        
        public string CostItemsJson { get; set; }
        
        public string TrainingItemsJson { get; set; }
        
        // Deserialized collections for easier access
        public List<ImpactItemDto> ImpactItems { get; set; }
        
        public List<CostItemDto> CostItems { get; set; }
        
        public List<TrainingItemDto> TrainingItems { get; set; }

        // Tab 2: MOC Review & Approval fields
        public string ApprovalNotes { get; set; }

        // Tab 3: MOC Implementation fields  
        public DateTime? ActualImplementationStartDate { get; set; }
        public DateTime? ActualClosingDate { get; set; }

        // Tab 1: Additional Initiator Information fields
        public string InitiatorName { get; set; }
        public string InitiatorDepartment { get; set; }
        public DateTime? InitiationDate { get; set; }

        // Multiselect fields (comma-separated IDs)
        public string OrganizationUnitIds { get; set; }
        public string ProcessIds { get; set; }
        public string DocumentManagementIds { get; set; }
        public string VerifiedByIds { get; set; }

    }
}