using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class GetAllTblHSEEnvironmentalAspectsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string EnvironmentalAspectNameFilter { get; set; }



    }
}