using GRC.Authorization.Users;
using GRC.Inspection;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using System.Collections.Generic;

namespace GRC.Inspection
{
	[Table("IncidentResponces")]
    public class IncidentResponce : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int? Reportable { get; set; }
		
		public virtual string ExternalOrganization { get; set; }
        public virtual string PersonalId { get; set; }

        public virtual string WhoNoified { get; set; }
        public virtual int? FiveId { get; set; }
		public virtual int? IncidentCrisisTeamId { get; set; }
		public virtual int? IncidentResponseTeamId { get; set; }
		public string FilePath { get; set; }
		public virtual string FileExtension { get; set; }

		public virtual string FileName { get; set; }

		public virtual int? FileSize { get; set; }

		public virtual DateTime? NotifiedDate { get; set; }
		
		public virtual int? PriorIncident { get; set; }
        public virtual string PriorIncidentDescription { get; set; }

        public virtual int? IncidentCondition { get; set; }
        public virtual string IncidentDescription { get; set; }


        public virtual int? IncidentRisk { get; set; }
		
		public virtual int? DirectCause { get; set; }
		
		public virtual int? RCA { get; set; }
		
		public virtual string RCADescription { get; set; }
		
		public virtual decimal? LWD { get; set; }
		
		public virtual int? IncidentCostId { get; set; }
		
		public virtual int? InvestigationRequired { get; set; }
		
		public virtual DateTime? TargetDate { get; set; }
		
		public virtual int? IncidentCalculatorId { get; set; }
		

		public virtual long? AssignedToId { get; set; }
		
        [ForeignKey("AssignedToId")]
		public User AssignedToFk { get; set; }
		
		public virtual int? IncidentId { get; set; }
		
        [ForeignKey("IncidentId")]
		public Incident IncidentFk { get; set; }


	}
}