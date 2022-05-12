using Abp.Application.Services.Dto;
using System;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetAllLinkedObjectivesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxLinkedObjectiveIdFilter { get; set; }
		public int? MinLinkedObjectiveIdFilter { get; set; }


		 public string ObjectiveDescriptionFilter { get; set; }

		 
    }
}