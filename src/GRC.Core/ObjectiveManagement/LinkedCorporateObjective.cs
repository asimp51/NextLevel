using GRC.ObjectiveManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.ObjectiveManagement
{
	[Table("LinkedCorporateObjectives")]
    public class LinkedCorporateObjective : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			


		public virtual int? ObjectiveId { get; set; }
		
        [ForeignKey("ObjectiveId")]
		public Objective ObjectiveFk { get; set; }
		
		public virtual int? CorporateObjectiveId { get; set; }
		
        [ForeignKey("CorporateObjectiveId")]
		public CorporateObjective CorporateObjectiveFk { get; set; }
		
    }
}