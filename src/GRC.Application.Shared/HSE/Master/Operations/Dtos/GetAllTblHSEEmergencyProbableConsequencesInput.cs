using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class GetAllTblHSEEmergencyProbableConsequencesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string EmergencyProbableConsequenceNameFilter { get; set; }

		public int IsActiveFilter { get; set; }



    }
}