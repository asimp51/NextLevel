using Abp.Organizations;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using System.Collections.Generic;
using GRC.Authorization.Users;
using GRC.LookUps;

namespace GRC.RiskManagement
{
	[Table("Risks")]
    public class Risk : FullAuditedEntity , IMayHaveTenant, IMayHaveOrganizationUnit, IMayHaveLocation
	{
			public int? TenantId { get; set; }
        public int? LocationId { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public virtual string AutoCode { get; set; }
        public virtual string Title { get; set; }
		
		public virtual string Description { get; set; }
		
		public virtual int? RiskType { get; set; }

		public virtual int? Progress { get; set; }
        public virtual int? ParentId { get; set; }

        public virtual int? IsDeparment { get; set; }


		public virtual int? RiskScope { get; set; }
		
		public virtual DateTime? DueDate { get; set; }
		public virtual DateTime? NextRiskDate { get; set; }
		public virtual int? RiskMatrixToolId { get; set; }


		public virtual long? OrganizationUnitId { get; set; }
		
        [ForeignKey("OrganizationUnitId")]
		public OrganizationUnit OrganizationUnitFk { get; set; }

		public virtual long? ApprovalId { get; set; }

		[ForeignKey("ApprovalId")]
		public User UserFk { get; set; }

		public virtual List<RiskActivity> RiskActivities { get; set; }
        public virtual int? MasterRecordId { get; set; }

        public virtual string ModuleName { get; set; }
        public virtual string RiskTeam { get; set; }


        public virtual int ModuleId { get; set; }

    }
}