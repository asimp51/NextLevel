using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class GetAllTblHSEEmergencyResponseTeamsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string NameFilter { get; set; }

		public string ContactNumberFilter { get; set; }

		public string AssignedResponsibilitiesFilter { get; set; }


		 public string TblHSEEmergencyTypeEmergencyTypeNameFilter { get; set; }

		 
    }
}