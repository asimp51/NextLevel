
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace GRC.OrganizationContext.Dtos
{
    public class ContextIssueDto : EntityDto
    {

		 public int? IssueTypeId { get; set; }
        public virtual long? OrganizationUnitId { get; set; }

        public int? IssueCategoryId { get; set; }
        public List<ContextImpactDto> ContextImpactList { get; set; }


    }
}