
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.OrganizationContext.Dtos
{
    public class CreateOrEditExternalIssueDto : EntityDto<int?>
    {

		public int IssueTypeId { get; set; }
		
		
		 public int? IssueCategoryId { get; set; }
		 
		 
    }
}