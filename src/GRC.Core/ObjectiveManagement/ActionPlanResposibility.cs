using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.ObjectiveManagement
{
	[Table("ActionPlanResposibilities")]
    public class ActionPlanResposibility : Entity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int ActionPlanId { get; set; }
		
		public virtual long UserId { get; set; }
		

    }
}