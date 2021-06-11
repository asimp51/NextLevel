using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Common
{
	[Table("ApplicationCommentses")]
    public class ApplicationComments : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string Comment { get; set; }
		
		public virtual int MasterRecordId { get; set; }
		
		public virtual string ModuleName { get; set; }
		
		public virtual string ModuleId { get; set; }
		
		public virtual string Username { get; set; }
		
		public virtual string FilePath { get; set; }
		
		public virtual int ParentId { get; set; }
		
		public virtual string Latitude { get; set; }
		
		public virtual string Longitude { get; set; }
		
		public virtual string Coordinates { get; set; }
		

    }
}