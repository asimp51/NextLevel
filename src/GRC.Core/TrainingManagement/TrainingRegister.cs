using GRC.TrainingManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using GRC.Authorization.Users;

namespace GRC.TrainingManagement
{
    [Table("TrainingRegisters")]
    public class TrainingRegister : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual int? Type { get; set; }

        public virtual string TrainerInfo { get; set; }

        public virtual DateTime? StartDate { get; set; }

        public virtual DateTime? EndDate { get; set; }
		public int? Duration { get; set; }


		public virtual string Location { get; set; }

        public virtual DateTime? Expiry { get; set; }

        public virtual string RenewalFrequency { get; set; }
		public virtual int? Frequency { get; set; }


		public virtual string Notes { get; set; }

        public virtual DateTime? BookingDate { get; set; }

        public virtual string TrainingProvider { get; set; }

       
		public virtual long? UserId { get; set; }

		[ForeignKey("UserId")]
		public User UserFk { get; set; }
		public virtual int? TrainingId { get; set; }

        [ForeignKey("TrainingId")]
        public Training TrainingFk { get; set; }
        public virtual int? ParentId { get; set; }

  
        public virtual byte[] Bytes { get; set; }
        public virtual int? FileSize { get; set; }

        public virtual string ContentType { get; set; }

        public virtual string FileExtension { get; set; }

        public virtual string FileName { get; set; }

        public virtual string FilePath { get; set; }

    }
}