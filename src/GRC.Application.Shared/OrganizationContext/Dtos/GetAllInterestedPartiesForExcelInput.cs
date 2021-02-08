using Abp.Application.Services.Dto;
using System;

namespace GRC.OrganizationContext.Dtos
{
    public class GetAllInterestedPartiesForExcelInput
    {
		public string Filter { get; set; }

		public string InterestedPartyNameFilter { get; set; }



    }
}