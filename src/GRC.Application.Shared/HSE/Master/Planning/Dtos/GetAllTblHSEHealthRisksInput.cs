using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class GetAllTblHSEHealthRisksInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string HealthRiskFilter { get; set; }



    }
}