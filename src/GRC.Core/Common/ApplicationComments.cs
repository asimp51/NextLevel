using GRC.Authorization.Users;
using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;

namespace GRC.Common
{
	[Table("ApplicationCommentses")]
    [Audited]
    public class ApplicationComments : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }

        public virtual string Comment { get; set; }
		
		public virtual int MasterRecordId { get; set; }
		
		public virtual string ModuleName { get; set; }
		
		public virtual int ModuleId { get; set; }

		public virtual byte[] Bytes { get; set; }

		public virtual string ContentType { get; set; }
        public virtual string FilePath { get; set; }

        public virtual string FileExtension { get; set; }

		public virtual string FileName { get; set; }

		public virtual long FileSize { get; set; }
		public virtual int ParentId { get; set; }
		
		public virtual string Latitude { get; set; }
		
		public virtual string Longitude { get; set; }
		
		public virtual string Coordinates { get; set; }
		
		public virtual int? ReadState { get; set; }
		
		public virtual int? ReceiverReadState { get; set; }
		

		public virtual long? UserId { get; set; }
		
        [ForeignKey("UserId")]
		public User UserFk { get; set; }
		
		public virtual long? TargetUserId { get; set; }
		
        [ForeignKey("TargetUserId")]
		public User TargetUserFk { get; set; }
		
    }
}