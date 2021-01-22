using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.OrganizationContext.Dtos
{
    public class GetInternalIssueForEditOutput
    {
		public CreateOrEditInternalIssueDto InternalIssue { get; set; }

		public string IssueCategoryIssueCategoryName { get; set;}


    }
}