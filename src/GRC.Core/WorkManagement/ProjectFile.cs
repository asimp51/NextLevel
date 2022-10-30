using GRC.WorkManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.WorkManagement
{
	[Table("ProjectFiles")]
    public class ProjectFile : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual byte? Bytes { get; set; }
		
		public virtual string FilePath { get; set; }
		
		public virtual string FileExtension { get; set; }
		
		public virtual string FileName { get; set; }
		
		public virtual string FileSize { get; set; }
		

		public virtual int? ProjectId { get; set; }
		
        [ForeignKey("ProjectId")]
		public Project ProjectFk { get; set; }
		
    }
}