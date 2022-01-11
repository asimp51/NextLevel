using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentCostHeadsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string HeadNameFilter { get; set; }

		public string DescriptionFilter { get; set; }



    }
}