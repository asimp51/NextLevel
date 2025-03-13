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

        public string Description { get; set; }

        public int? IsRisk { get; set; }

        public int? ModuleId { get; set; }

        public string ModuleName { get; set; }

        public string AutoCode { get; set; }

        public int? RecordId { get; set; }

        public int? IsApproved { get; set; }

        public string Signature { get; set; }

        public DateTime? ImplementationDate { get; set; }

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

        public long? AssignedToId { get; set; }

        public long? ImplementedById { get; set; }

        public int? TypeOfChangeId { get; set; }

        public long? OrganizationUnitId { get; set; }

        public List<RiskIdentificationDto> RiskIdentification { get; set; }
        public long[] Approvers { get; set; }

       public long[] Communicated { get; set; }

        public virtual byte[] Bytes { get; set; }

        public virtual string ContentType { get; set; }

        public virtual string CommunicatedTo { get; set; }

        public virtual string FileExtension { get; set; }

        public virtual string FileName { get; set; }

        public virtual long FileSize { get; set; }

    }
}