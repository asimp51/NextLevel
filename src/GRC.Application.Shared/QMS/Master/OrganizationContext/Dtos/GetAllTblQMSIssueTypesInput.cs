using Abp.Application.Services.Dto;
using System;

namespace GRC.QMS.Master.OrganizationContext.Dtos
{
    public class GetAllTblQMSIssueTypesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string IssueTypeNameFilter { get; set; }



    }
}