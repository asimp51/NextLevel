using Abp.Application.Services.Dto;
using System;

namespace GRC.Inpection.Dtos
{
    public class GetAllCurrenciesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string CountryFilter { get; set; }

		public string CurrencyNameFilter { get; set; }

		public string CodeFilter { get; set; }

		public string SymbolFilter { get; set; }



    }
}