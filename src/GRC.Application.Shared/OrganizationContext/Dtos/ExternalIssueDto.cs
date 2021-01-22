
using System;
using Abp.Application.Services.Dto;

namespace GRC.OrganizationContext.Dtos
{
    public class ExternalIssueDto : EntityDto
    {
		public int IssueTypeId { get; set; }


		 public int? IssueCategoryId { get; set; }

		 
    }
}