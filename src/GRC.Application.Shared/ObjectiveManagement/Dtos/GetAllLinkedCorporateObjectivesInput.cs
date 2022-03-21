using Abp.Application.Services.Dto;
using System;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetAllLinkedCorporateObjectivesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }


		 public string ObjectiveDescriptionFilter { get; set; }

		 		 public string CorporateObjectiveObjectiveFilter { get; set; }

		 
    }
}