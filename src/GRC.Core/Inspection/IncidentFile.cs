using GRC.Inspection;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Inspection
{
	[Table("IncidentFiles")]
    public class IncidentFile : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string FilePath { get; set; }
		
		public virtual int Status { get; set; }
		
		public virtual string FileExtension { get; set; }
		
		public virtual string FileName { get; set; }
		
		public virtual decimal FileSize { get; set; }
		

		public virtual int? IncidentId { get; set; }
		
        [ForeignKey("IncidentId")]
		public Incident IncidentFk { get; set; }
		
    }
}