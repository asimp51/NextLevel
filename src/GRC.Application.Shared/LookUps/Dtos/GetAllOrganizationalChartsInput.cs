using Abp.Application.Services.Dto;
using System;

namespace GRC.LookUps.Dtos
{
    public class GetAllOrganizationalChartsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public long? MaxParentIdFilter { get; set; }
		public long? MinParentIdFilter { get; set; }


		 public string UserNameFilter { get; set; }

		 
    }
}