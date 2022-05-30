using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentHarmsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxHarmIdFilter { get; set; }
		public int? MinHarmIdFilter { get; set; }


		 public string IncidentIncidentNameFilter { get; set; }

		 
    }
}