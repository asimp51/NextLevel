using Abp.Organizations;
using GRC.Authorization.Users;
using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.MOC
{
	[Table("ManagementOfChanges")]
    public class ManagementOfChange : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }

		public virtual string MOCCode { get; set; }

		public virtual int? ChangeType { get; set; }
		public virtual string FilePath { get; set; }

		public virtual string FileExtension { get; set; }

		public virtual string FileName { get; set; }

		public virtual int? FileSize { get; set; }

		public virtual int? ChangeSource { get; set; }
		
		public virtual string OtherChange { get; set; }
		
		public virtual string OtherSource { get; set; }
		
		public virtual string Description { get; set; }
		
		public virtual int? IsRisk { get; set; }
		
		public virtual int? ModuleId { get; set; }
		
		public virtual string ModuleName { get; set; }
		
		public virtual int? RecordId { get; set; }
		
		public virtual int? IsApproved { get; set; }
		
		public virtual string Signature { get; set; }
		
		public virtual int? IsImplemented { get; set; }
		
		public virtual DateTime? ImplementationDate { get; set; }
		
		public virtual string ImplementeeSignature { get; set; }
		

		public virtual long? OrganizationUnitId { get; set; }
		
        [ForeignKey("OrganizationUnitId")]
		public OrganizationUnit OrganizationUnitFk { get; set; }
		
		public virtual long? AssignedToId { get; set; }
		
        [ForeignKey("AssignedToId")]
		public User AssignedToFk { get; set; }
		
		public virtual long? ImplementedById { get; set; }
		
        [ForeignKey("ImplementedById")]
		public User ImplementedByFk { get; set; }
		
    }
}