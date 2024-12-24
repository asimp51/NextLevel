using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.MRM
{
	[Table("AgendaMinutes")]
    public class AgendaMinute : Entity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string Notes { get; set; }
		
		public virtual int AgendaId { get; set; }
		
		public virtual string FilePath { get; set; }
		public virtual string FileExtension { get; set; }

		public virtual string FileName { get; set; }

		public virtual int? FileSize { get; set; }
		public virtual bool AssignTask { get; set; }

        [ForeignKey("AgendaId")]
        public ManagementReviewAgenda ManagementReviewAgendaFk { get; set; }

    }
}