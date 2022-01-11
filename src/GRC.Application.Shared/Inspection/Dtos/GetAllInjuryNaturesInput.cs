using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllInjuryNaturesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string InjuryNatureFilter { get; set; }

		public string DescriptionFilter { get; set; }



    }
}