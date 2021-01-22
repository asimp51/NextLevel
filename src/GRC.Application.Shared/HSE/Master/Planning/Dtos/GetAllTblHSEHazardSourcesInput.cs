using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class GetAllTblHSEHazardSourcesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string HazardSourceNameFilter { get; set; }



    }
}