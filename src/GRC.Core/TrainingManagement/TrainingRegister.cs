using GRC.TrainingManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.TrainingManagement
{
    [Table("TrainingRegisters")]
    public class TrainingRegister : Entity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual int? Type { get; set; }

        public virtual string TrainerInfo { get; set; }

        public virtual DateTime? StartDate { get; set; }

        public virtual DateTime? EndDate { get; set; }

        public virtual string Location { get; set; }

        public virtual DateTime? Expiry { get; set; }

        public virtual string RenewalFrequency { get; set; }

        public virtual string Notes { get; set; }

        public virtual DateTime? BookingDate { get; set; }

        public virtual string TrainingProvider { get; set; }

        public virtual int? SelfAssessmentId { get; set; }

        public virtual int? ManagerAssessmentId { get; set; }

        public virtual string SelfNotes { get; set; }

        public virtual string ManagerNoted { get; set; }
        public virtual int? ParentId { get; set; }


        public virtual int? TrainingId { get; set; }

        [ForeignKey("TrainingId")]
        public Training TrainingFk { get; set; }


        public virtual byte[] SBytes { get; set; }

        public virtual string SContentType { get; set; }

        public virtual string SFileExtension { get; set; }

        public virtual string SFileName { get; set; }
        public virtual byte[] MBytes { get; set; }

        public virtual string MContentType { get; set; }

        public virtual string MFileExtension { get; set; }

        public virtual string MFileName { get; set; }

    }
}