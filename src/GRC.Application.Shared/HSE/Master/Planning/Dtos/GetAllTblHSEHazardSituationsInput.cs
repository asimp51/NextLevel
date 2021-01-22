using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class GetAllTblHSEHazardSituationsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string HazardSituationNameFilter { get; set; }



    }
}