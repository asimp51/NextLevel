using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.HSE.Master.WasteManagement
{
	[Table("tblHSEAirEmissionUnits")]
    public class TblHSEAirEmissionUnit : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string AirEmissionUnitName { get; set; }
		

    }
}