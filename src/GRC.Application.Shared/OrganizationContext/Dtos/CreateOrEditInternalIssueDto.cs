
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.OrganizationContext.Dtos
{
    public class CreateOrEditInternalIssueDto : EntityDto<int?>
    {

		public int IssueTypeId { get; set; }
		
		
		 public int? IssueCategoryId { get; set; }
		public List<int> NegativeImpactIds { get; set; }


		public List<int> PositiveImpactIds { get; set; }


	}
}