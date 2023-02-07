
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace GRC.OrganizationContext.Dtos
{
    public class InterestedPartyDto : EntityDto
    {
		public string InterestedPartyName { get; set; }
        public virtual long? OrganizationUnitId { get; set; }

        public List<InterestedPartyIssueDto> InterestedPartyIssueList { get; set; }


    }
}