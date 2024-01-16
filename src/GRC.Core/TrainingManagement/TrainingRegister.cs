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

        public virtual DateTime Expiry { get; set; }

        public virtual string RenewalFrequency { get; set; }

        public virtual string Notes { get; set; }

        public virtual DateTime? BookingDate { get; set; }

        public virtual string TrainingProvider { get; set; }

        public virtual int? TrainingId { get; set; }

        [ForeignKey("TrainingId")]
        public Training TrainingFk { get; set; }

    }
}