using GRC.LookUps;
using Abp.Organizations;
using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using System.Collections.Generic;

namespace GRC.ObjectiveManagement
{
	[Table("Objectives")]
    public class Objective : FullAuditedEntity , IMayHaveTenant, IMayHaveOrganizationUnit
	{
			public int? TenantId { get; set; }
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public virtual string AutoCode { get; set; }
        public int? LocationId { get; set; }
        public virtual string Description { get; set; }
		
		public virtual bool IsArchieve { get; set; }
		public virtual bool IsLinked { get; set; }
		public virtual bool Favorite { get; set; }

		public virtual string Score { get; set; }
		
		public virtual string ObjectivePeriod { get; set; }
		
		public virtual DateTime? FromDate { get; set; }
		
		public virtual DateTime? ToDate { get; set; }
		
		public virtual int? IsQuarterly { get; set; }
		
		public virtual int? Progress { get; set; }
		
		public virtual int? IsTeam { get; set; }
		public virtual int? Type { get; set; }


		public virtual int? ObjectiveLevelId { get; set; }
		
        [ForeignKey("ObjectiveLevelId")]
		public ObjectiveLevel ObjectiveLevelFk { get; set; }
		
		public virtual long? OrganizationUnitId { get; set; }
		
        [ForeignKey("OrganizationUnitId")]
		public OrganizationUnit OrganizationUnitFk { get; set; }
		
		public virtual long? UserId { get; set; }
		
        [ForeignKey("UserId")]
		public User UserFk { get; set; }
		
		public virtual int? TeamId { get; set; }
		
        [ForeignKey("TeamId")]
		public TblTeam TeamFk { get; set; }
        public virtual string Title { get; set; }

        public virtual int? ResultType { get; set; }

        public virtual string ResultTypeName { get; set; }

        public virtual string StartValue { get; set; }

        public virtual string TargetValue { get; set; }

        public virtual int? Status { get; set; }


        public virtual DateTime? DueDate { get; set; }


        public virtual long? AssignedTo { get; set; }

        [ForeignKey("AssignedTo")]
        public User AssignedToFk { get; set; }

       

        public virtual int? ParentId { get; set; }


        public List<LinkedObjective> LinkedObjectives { get; set; }


	}
}