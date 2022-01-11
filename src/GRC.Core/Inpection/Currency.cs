using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Inpection
{
	[Table("Currencies")]
    public class Currency : Entity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string Country { get; set; }
		
		public virtual string CurrencyName { get; set; }
		
		public virtual string Code { get; set; }
		
		public virtual string Symbol { get; set; }
		

    }
}