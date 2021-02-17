using Abp.Application.Services.Dto;
using System;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetAllObjectiveHintsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string HintFilter { get; set; }



    }
}