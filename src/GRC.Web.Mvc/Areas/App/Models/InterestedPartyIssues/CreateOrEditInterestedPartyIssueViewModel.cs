using GRC.OrganizationContext.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.InterestedPartyIssues
{
    public class CreateOrEditInterestedPartyIssueViewModel
    {
       public List<CreateOrEditInterestedPartyIssueDto> InterestedPartyIssue { get; set; }

	   		public string InterestedPartyInterestedPartyName { get; set;}


       public List<InterestedPartyIssueInterestedPartyLookupTableDto> InterestedPartyIssueInterestedPartyList { get; set;}


	   //public bool IsEditMode => InterestedPartyIssue.Id.HasValue;
    }
}