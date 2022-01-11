
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.LookUps.Dtos
{
    public class CreateOrEditCountryDto : EntityDto<int?>
    {

		[StringLength(CountryConsts.MaxnameLength, MinimumLength = CountryConsts.MinnameLength)]
		public string name { get; set; }
		
		
		[StringLength(CountryConsts.MaxcodeLength, MinimumLength = CountryConsts.MincodeLength)]
		public string code { get; set; }
		
		
		[StringLength(CountryConsts.Maxdial_codeLength, MinimumLength = CountryConsts.Mindial_codeLength)]
		public string dial_code { get; set; }
		
		
		[StringLength(CountryConsts.Maxcurrency_nameLength, MinimumLength = CountryConsts.Mincurrency_nameLength)]
		public string currency_name { get; set; }
		
		
		[StringLength(CountryConsts.Maxcurrency_symbolLength, MinimumLength = CountryConsts.Mincurrency_symbolLength)]
		public string currency_symbol { get; set; }
		
		
		[StringLength(CountryConsts.Maxcurrency_codeLength, MinimumLength = CountryConsts.Mincurrency_codeLength)]
		public string currency_code { get; set; }
		
		

    }
}