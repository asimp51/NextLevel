using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.LookUps
{
	[Table("Countries")]
    public class Country : Entity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[StringLength(CountryConsts.MaxnameLength, MinimumLength = CountryConsts.MinnameLength)]
		public virtual string name { get; set; }
		
		[StringLength(CountryConsts.MaxcodeLength, MinimumLength = CountryConsts.MincodeLength)]
		public virtual string code { get; set; }
		
		[StringLength(CountryConsts.Maxdial_codeLength, MinimumLength = CountryConsts.Mindial_codeLength)]
		public virtual string dial_code { get; set; }
		
		[StringLength(CountryConsts.Maxcurrency_nameLength, MinimumLength = CountryConsts.Mincurrency_nameLength)]
		public virtual string currency_name { get; set; }
		
		[StringLength(CountryConsts.Maxcurrency_symbolLength, MinimumLength = CountryConsts.Mincurrency_symbolLength)]
		public virtual string currency_symbol { get; set; }
		
		[StringLength(CountryConsts.Maxcurrency_codeLength, MinimumLength = CountryConsts.Mincurrency_codeLength)]
		public virtual string currency_code { get; set; }
		

    }
}