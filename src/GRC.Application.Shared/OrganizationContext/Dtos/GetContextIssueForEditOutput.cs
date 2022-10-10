using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.OrganizationContext.Dtos
{
    public class GetContextIssueForEditOutput
    {
		public CreateOrEditContextIssueDto ContextIssue { get; set; }

        public string IssueTypeIssueTypeName { get; set;}

		public string IssueCategoryIssueCategoryName { get; set;}


    }
}