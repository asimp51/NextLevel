
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.OrganizationContext.Dtos
{
    public class CreateOrEditInterestedPartyDto : EntityDto<int?>
    {

		[Required]
		public string InterestedPartyName { get; set; }

        public List<InterestedPartyIssueDto> InterestedPartyIssueList { get; set; }
        public virtual long? OrganizationUnitId { get; set; }

    }
}