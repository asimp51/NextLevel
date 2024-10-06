
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.OrganizationContext.Dtos
{
    public class CreateOrEditContextIssueDto : EntityDto<int?>
    {

		 public int? IssueTypeId { get; set; }
		 
		 		 public int IssueCategoryId { get; set; }
		public List<ContextIssueDto> ContextIssueList { get; set; }
        public virtual long? OrganizationUnitId { get; set; }
        public List<ContextImpactDto> ContextImpactList { get; set; }

        public List<SelectListItem> IssueTypes { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Internal" },
        new SelectListItem { Value = "2", Text = "External" },



    };


    }
}