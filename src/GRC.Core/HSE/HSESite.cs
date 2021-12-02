using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.HSE
{
	[Table("HSESites")]
    public class HSESite : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string SiteName { get; set; }
		
		public virtual string Location { get; set; }
		public virtual string Longitude { get; set; }
		public virtual string Latitude { get; set; }

		public virtual string FileName { get; set; }
		
		public virtual string FileExtension { get; set; }
		
		public virtual string FilePath { get; set; }
		
		public virtual int? FileSize { get; set; }
		

    }
}