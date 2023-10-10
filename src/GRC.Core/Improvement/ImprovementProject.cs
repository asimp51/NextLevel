using GRC.LookUps;
using GRC.Authorization.Users;
using GRC.Authorization.Users;
using Abp.Organizations;
using GRC.Authorization.Users;
using GRC.Improvement;
using GRC.Improvement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;

namespace GRC.Improvement
{
	[Table("ImprovementProjects")]
    [Audited]
    public class ImprovementProject : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public virtual string AutoCode { get; set; }
        [Required]
		public virtual string Title { get; set; }
		
		public virtual string FilePath { get; set; }
		public virtual string FileExtension { get; set; }

		public virtual string FileName { get; set; }

		public virtual int? FileSize { get; set; }

		public virtual string Description { get; set; }
		
		public virtual int? Status { get; set; }
		
		public virtual int? Priority { get; set; }
		
		public virtual decimal? Budget { get; set; }
		
		public virtual DateTime? StartDate { get; set; }
		
		public virtual DateTime? EndDate { get; set; }
		
		public virtual int? Progress { get; set; }
		
		public virtual bool IsApproved { get; set; }
		
		public virtual int? IsTeam { get; set; }
		

		public virtual int? TeamId { get; set; }
		
        [ForeignKey("TeamId")]
		public TblTeam TeamFk { get; set; }
		
		public virtual long? ProjectManagerId { get; set; }
		
        [ForeignKey("ProjectManagerId")]
		public User ProjectManagerFk { get; set; }
		
		public virtual long? ProjectApproverId { get; set; }
		
        [ForeignKey("ProjectApproverId")]
		public User ProjectApproverFk { get; set; }
		
		public virtual long? DepartmentId { get; set; }
		
        [ForeignKey("DepartmentId")]
		public OrganizationUnit DepartmentFk { get; set; }
		
		public virtual long? ResponsibilityId { get; set; }
		
        [ForeignKey("ResponsibilityId")]
		public User ResponsibilityFk { get; set; }
		
		public virtual int? ProjectTypeId { get; set; }
		
        [ForeignKey("ProjectTypeId")]
		public ProjectType ProjectTypeFk { get; set; }
		
		public virtual int? ProjectSubTypeId { get; set; }
		
        [ForeignKey("ProjectSubTypeId")]
		public ProjectSubType ProjectSubTypeFk { get; set; }
		
    }
}