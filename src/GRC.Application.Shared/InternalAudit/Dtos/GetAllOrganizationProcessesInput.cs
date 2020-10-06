using Abp.Application.Services.Dto;
using System;

namespace GRC.InternalAudit.Dtos
{
    public class GetAllOrganizationProcessesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string OrganizationProcessNameFilter { get; set; }



    }
}