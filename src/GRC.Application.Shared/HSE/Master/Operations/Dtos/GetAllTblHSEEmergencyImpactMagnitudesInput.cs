using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class GetAllTblHSEEmergencyImpactMagnitudesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string EmergencyImpactMagnitudeNameFilter { get; set; }



    }
}