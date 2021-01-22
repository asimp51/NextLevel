using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class GetAllTblHSEAspectSituationsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string AspectSituationNameFilter { get; set; }



    }
}