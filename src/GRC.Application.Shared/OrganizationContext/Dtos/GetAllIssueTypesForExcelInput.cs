using Abp.Application.Services.Dto;
using System;

namespace GRC.OrganizationContext.Dtos
{
    public class GetAllIssueTypesForExcelInput
    {
		public string Filter { get; set; }

		public string IssueTypeNameFilter { get; set; }



    }
}