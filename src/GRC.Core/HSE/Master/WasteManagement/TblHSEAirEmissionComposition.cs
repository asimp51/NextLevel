using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.HSE.Master.WasteManagement
{
	[Table("tblHSEAirEmissionCompositions")]
    public class TblHSEAirEmissionComposition : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string AirEmissionCompositionName { get; set; }
		

    }
}