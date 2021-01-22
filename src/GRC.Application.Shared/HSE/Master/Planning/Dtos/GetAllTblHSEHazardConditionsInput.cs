using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class GetAllTblHSEHazardConditionsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string HazardConditionNameFilter { get; set; }



    }
}