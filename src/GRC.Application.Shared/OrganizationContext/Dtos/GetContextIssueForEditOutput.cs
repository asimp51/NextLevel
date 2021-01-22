using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.OrganizationContext.Dtos
{
    public class GetContextIssueForEditOutput
    {
		public CreateOrEditContextIssueDto ContextIssue { get; set; }

		public string IssueTypeIssueTypeName { get; set;}

		public string IssueCategoryIssueCategoryName { get; set;}


    }
}