using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentAssaultsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }


		 public string UserNameFilter { get; set; }

		 		 public string OrganizationUnitDisplayNameFilter { get; set; }

		 		 public string IncidentIncidentNameFilter { get; set; }

		 
    }
}