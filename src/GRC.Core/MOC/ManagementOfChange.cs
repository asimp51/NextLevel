using GRC.Authorization.Users;
using GRC.Authorization.Users;
using GRC.MOC;
using Abp.Organizations;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using GRC.MOC.Dtos;
using System.Collections.Generic;
using GRC.WorkManagement;
using GRC.BCM;

namespace GRC.MOC
{
    [Table("ManagementOfChanges")]
    public class ManagementOfChange : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }
        public int? LocationId { get; set; }
        public virtual int? ChangeSource { get; set; }
        public virtual int? ChangePriority { get; set; }
        public virtual int? ChangeDuration { get; set; }
        public virtual string Description { get; set; }
        public virtual string AffectedStakeholders { get; set; }

        public virtual string Reason { get; set; }
        public virtual string Benefit { get; set; }
        public virtual string ImpactAssessment { get; set; }

        public virtual int? IsRisk { get; set; }
        public virtual int? DocumentManagementId { get; set; }


        public virtual int? ModuleId { get; set; }

        public virtual string ModuleName { get; set; }

        public virtual int? RecordId { get; set; }

        public virtual int? IsApproved { get; set; }

        public virtual string Signature { get; set; }

        public virtual DateTime? ImplementationDate { get; set; }
        public virtual int? ImplementationStatus { get; set; }

        public virtual string ImplementationNotes { get; set; }

        public virtual string PostEvaluationMethod { get; set; }
        public virtual string PostEvaluationResult { get; set; }
        public virtual DateTime? ImplementationClosingDate { get; set; }


        public virtual DateTime? AprrovalDate { get; set; }

        public virtual string ImplementeeSignature { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public virtual string AutoCode { get; set; }
        public virtual string MitigationAction { get; set; }

        public virtual bool IsCustomer { get; set; }

        public virtual string CustomerEmails { get; set; }

        public virtual bool IsDocumentModified { get; set; }

        public virtual bool IsPersonnelTrained { get; set; }

        public virtual bool IsCustomerNotified { get; set; }

        public virtual int? IsFormalStudy { get; set; }

        public virtual string StudyDetails { get; set; }
        public virtual string DocumentationUpdates { get; set; }
        public virtual string CostDetails { get; set; }


        public virtual int? IsFormalTraining { get; set; }
        public virtual string TrainingDetails { get; set; }


        public virtual string RiskAssessment { get; set; }
        public virtual string ImplementationPlan { get; set; }
        public virtual string ResourceRequired { get; set; }
        public virtual string CommunicationPlan { get; set; }


        public virtual long? AssignedToId { get; set; }

        [ForeignKey("AssignedToId")]
        public User AssignedToFk { get; set; }

        public virtual long? ImplementedById { get; set; }

        [ForeignKey("ImplementedById")]
        public User ImplementedByFk { get; set; }

        public virtual long? VerifiedById { get; set; }

        [ForeignKey("VerifiedById")]
        public User VerifiedByFk { get; set; }

        // Personnel Change - User affected by the change
        public virtual long? PersonnelUserId { get; set; }

        [ForeignKey("PersonnelUserId")]
        public User PersonnelUserFk { get; set; }

        public virtual int? TypeOfChangeId { get; set; }

        [ForeignKey("TypeOfChangeId")]
        public TypeOfChange TypeOfChangeFk { get; set; }

              public virtual long? OrganizationUnitId { get; set; }

        [ForeignKey("OrganizationUnitId")]
        public OrganizationUnit OrganizationUnitFk { get; set; }

        public virtual int? ProcessId { get; set; }

        [ForeignKey("ProcessId")]
        public BIProcess BIProcessFk { get; set; }

        public virtual int? VendorId { get; set; }

        [ForeignKey("VendorId")]
        public Vendor VendorFk { get; set; }

        public virtual int? SoftwareId { get; set; }

        [ForeignKey("SoftwareId")]
        public BCSoftware SoftwareFk { get; set; }

        public virtual int? MOCCategoryId { get; set; }

        [ForeignKey("MOCCategoryId")]
        public TypeOfChange MOCCategoryFk { get; set; }

        public virtual int? MOCSubCategoryId { get; set; }

        [ForeignKey("MOCSubCategoryId")]
        public TypeOfChange MOCSubCategoryFk { get; set; }

        public virtual byte[] Bytes { get; set; }

        public virtual string ContentType { get; set; }

        public virtual string CommunicatedTo { get; set; }

        public virtual string FileExtension { get; set; }

        public virtual string FileName { get; set; }
        public virtual long FileSize { get; set; }
        public virtual int? ProjectFileId { get; set; }


        [ForeignKey("ProjectFileId")]
        public ProjectFile ProjectFileFk { get; set; }
        public virtual List<RiskIdentification> RiskIdentification { get; set; }

        // JSON fields for storing serialized objects
        public virtual string ImpactItemsJson { get; set; }
        
        public virtual string CostItemsJson { get; set; }
        
        public virtual string TrainingItemsJson { get; set; }

        // Tab 2: MOC Review & Approval fields
        public virtual int? FlowType { get; set; }
        public virtual string ApprovalNotes { get; set; }

        // Tab 3: MOC Implementation fields  
        public virtual DateTime? ActualImplementationStartDate { get; set; }
        public virtual DateTime? ActualClosingDate { get; set; }

        // Tab 1: Additional Initiator Information fields
        public virtual string InitiatorName { get; set; }
        public virtual string InitiatorDepartment { get; set; }
        public virtual DateTime? InitiationDate { get; set; }

        // Multiselect fields (comma-separated IDs)
        public virtual string OrganizationUnitIds { get; set; }
        public virtual string ProcessIds { get; set; }
        public virtual string DocumentManagementIds { get; set; }
        public virtual string VerifiedByIds { get; set; }

    }
}