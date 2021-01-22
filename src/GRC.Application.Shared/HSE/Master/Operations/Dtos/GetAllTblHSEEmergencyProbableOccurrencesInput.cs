using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class GetAllTblHSEEmergencyProbableOccurrencesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string EmergencyProbableOccurrenceNameFilter { get; set; }



    }
}