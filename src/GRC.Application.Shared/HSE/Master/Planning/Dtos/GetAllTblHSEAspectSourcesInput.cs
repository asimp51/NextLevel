using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class GetAllTblHSEAspectSourcesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string AspectSourceNameFilter { get; set; }



    }
}