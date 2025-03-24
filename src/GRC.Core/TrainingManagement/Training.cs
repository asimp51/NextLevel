using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using System.Collections.Generic;

namespace GRC.TrainingManagement
{
    [Table("Trainings")]
    public class Training : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

		[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
		public virtual string AutoCode { get; set; }
		[Required]
        public virtual string Title { get; set; }

        public virtual string Description { get; set; }
        public virtual string TrainingProvider { get; set; }
        public virtual string Companies { get; set; }

        public virtual int? ExpiryNo { get; set; }
        public virtual  int? ExpiryFrequency { get; set; }
        public virtual List<SkillSetTraining> SkillSetTrainings { get; set; }


    }
}