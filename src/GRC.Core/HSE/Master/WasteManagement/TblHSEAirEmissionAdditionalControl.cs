using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.HSE.Master.WasteManagement
{
	[Table("tblHSEAirEmissionAdditionalControls")]
    public class TblHSEAirEmissionAdditionalControl : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string AirEmissionAdditionalControlName { get; set; }
		

    }
}