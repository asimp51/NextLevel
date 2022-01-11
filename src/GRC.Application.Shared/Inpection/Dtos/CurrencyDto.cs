
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inpection.Dtos
{
    public class CurrencyDto : EntityDto
    {
		public string Country { get; set; }

		public string CurrencyName { get; set; }

		public string Code { get; set; }

		public string Symbol { get; set; }



    }
}