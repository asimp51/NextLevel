using Abp.Application.Services.Dto;
using System;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetAllCorporateObjectivesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string ObjectiveFilter { get; set; }



    }
}