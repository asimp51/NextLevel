using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.CAR.Dtos
{
    public class CANotificationDto : AuditedEntityDto<int?>
    {
        public string AutoCode { get; set; }
        public DateTime? CorrectionDueDate { get; set; }
        public DateTime? CorrectionVerificationDueDate { get; set; }
        public virtual DateTime? CorrectionActionTakekByLastModifiedTime { get; set; }
        public int? CorrectionVerificationDuration { get; set; }
        public virtual int? CorrectionVerificationFrequency { get; set; }
        public DateTime? InvestigationDueDate { get; set; }
        public DateTime? ReviewAndApproveDate { get; set; }
        public virtual int? ReviewApprovalFrequency { get; set; }
        public virtual DateTime? RCALastModifeidDate { get; set; }
        public int? ReviewApprovalDuration { get; set; }
        public virtual int? CorrectiveFrequency { get; set; }
        public DateTime? CorrectiveDate { get; set; }
        public virtual DateTime? ReviewAndApprovedLastModifiedTime { get; set; }
        public int? CorrectiveDuration { get; set; }
        public DateTime? ReviewAndVerificationDate { get; set; }
        public virtual int? ReviewVerificationFrequency { get; set; }
        public virtual DateTime? ImplementationModifiedDate { get; set; }
        public int? ReviewVerificationDuration { get; set; }
      




    }
}
