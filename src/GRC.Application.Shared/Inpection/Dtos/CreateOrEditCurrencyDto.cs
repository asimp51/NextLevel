
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inpection.Dtos
{
    public class CreateOrEditCurrencyDto : EntityDto<int?>
    {

		public string Country { get; set; }
		
		
		public string CurrencyName { get; set; }
		
		
		public string Code { get; set; }
		
		
		public string Symbol { get; set; }
		
		

    }
}