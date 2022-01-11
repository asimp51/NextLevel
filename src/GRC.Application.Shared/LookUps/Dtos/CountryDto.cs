
using System;
using Abp.Application.Services.Dto;

namespace GRC.LookUps.Dtos
{
    public class CountryDto : EntityDto
    {
		public string name { get; set; }

		public string code { get; set; }

		public string dial_code { get; set; }

		public string currency_name { get; set; }

		public string currency_symbol { get; set; }

		public string currency_code { get; set; }



    }
}