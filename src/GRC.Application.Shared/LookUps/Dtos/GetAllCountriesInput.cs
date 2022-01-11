using Abp.Application.Services.Dto;
using System;

namespace GRC.LookUps.Dtos
{
    public class GetAllCountriesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string nameFilter { get; set; }

		public string codeFilter { get; set; }

		public string dial_codeFilter { get; set; }

		public string currency_nameFilter { get; set; }

		public string currency_symbolFilter { get; set; }

		public string currency_codeFilter { get; set; }



    }
}