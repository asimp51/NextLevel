using GRC.ObjectiveManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.ObjectiveManagement
{
	[Table("LinkedObjectives")]
    public class LinkedObjective : Entity , IMayHaveTenant
    {
			public int? TenantId { get; set; }

		public virtual int? LinkedObjectiveType { get; set; }

		public virtual int LinkedObjectiveId { get; set; }
		

		public virtual int? ObjectiveId { get; set; }
		
        [ForeignKey("ObjectiveId")]
		public Objective ObjectiveFk { get; set; }
		
    }
}