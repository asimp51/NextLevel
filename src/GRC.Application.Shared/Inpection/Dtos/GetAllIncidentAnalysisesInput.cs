using Abp.Application.Services.Dto;
using System;

namespace GRC.Inpection.Dtos
{
    public class GetAllIncidentAnalysisesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string NameFilter { get; set; }

		public string FontIconFilter { get; set; }

		public string DescriptionFilter { get; set; }



    }
}