using Abp.Application.Services.Dto;
using System;

namespace GRC.OrganizationContext.Dtos
{
    public class GetAllInterestedPartiesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string InterestedPartyNameFilter { get; set; }



    }
}