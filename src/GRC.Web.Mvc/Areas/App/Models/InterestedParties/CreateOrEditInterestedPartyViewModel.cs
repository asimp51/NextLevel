using GRC.OrganizationContext.Dtos;

using Abp.Extensions;
using GRC.RiskManagement.Dtos;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.InterestedParties
{
    public class CreateOrEditInterestedPartyModalViewModel
    {
       public CreateOrEditInterestedPartyDto InterestedParty { get; set; }


        public List<RiskOrganizationUnitLookupTableDto> InterestedPartiesOrganizationUnitList { get; set; }
        public List<InterestedPartyIssueDto> InterestedPartiesIssueList { get; set; }

        public bool IsEditMode => InterestedParty.Id.HasValue;
    }
}