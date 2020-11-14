using Abp.Application.Services.Dto;
using System;

namespace GRC.LookUps.Dtos
{
    public class GetAllLTMonitoringFrequenciesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string FrequencyNameFilter { get; set; }



    }
}