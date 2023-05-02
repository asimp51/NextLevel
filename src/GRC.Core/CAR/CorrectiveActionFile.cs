using GRC.CAR;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.CAR
{
	[Table("CorrectiveActionFiles")]
    public class CorrectiveActionFile : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
        public virtual byte[] Bytes { get; set; }

        public virtual string ContentType { get; set; }

        public virtual string FilePath { get; set; }
		public virtual string FileExtension { get; set; }

		public virtual string FileName { get; set; }

		public virtual long? FileSize { get; set; }

		public virtual int? Status { get; set; }

		public virtual string StatusName { get; set; }

		public virtual int? CorrectiveActionId { get; set; }
		
        [ForeignKey("CorrectiveActionId")]
		public CorrectiveAction CorrectiveActionFk { get; set; }
		
    }
}