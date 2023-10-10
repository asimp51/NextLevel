using System;
using Abp.Application.Services.Dto;

namespace GRC.MOC.Dtos
{
    public class ManagementOfChangeDto : AuditedEntityDto
    {
        public int? ChangeSource { get; set; }

        public string Description { get; set; }

        public int? IsRisk { get; set; }

        public int? ModuleId { get; set; }
        public int? FlowType { get; set; }

        public string ModuleName { get; set; }

        public int? RecordId { get; set; }

        public int? IsApproved { get; set; }

        public string Signature { get; set; }

        public DateTime? ImplementationDate { get; set; }

        public string ImplementeeSignature { get; set; }

        public string AutoCode { get; set; }

        public string MitigationAction { get; set; }

        public bool IsCustomer { get; set; }

        public string CustomerEmails { get; set; }

        public bool IsDocumentModified { get; set; }

        public bool IsPersonnelTrained { get; set; }

        public bool IsCustomerNotified { get; set; }

        public long? AssignedToId { get; set; }

        public long? ImplementedById { get; set; }

        public int? TypeOfChangeId { get; set; }

        public long? OrganizationUnitId { get; set; }

        public string TypeOfChangeTitle { get; set; }
        public virtual byte[] Bytes { get; set; }

        public virtual string ContentType { get; set; }

        public virtual string CommunicatedTo { get; set; }

        public virtual string FileExtension { get; set; }

        public virtual string FileName { get; set; }

    }
}